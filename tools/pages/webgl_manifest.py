#!/usr/bin/env python3
"""Unity WebGL 成果物のマニフェスト作成と検証（ADR-0009 / ADR-0010）。

同じコードで作成（Muse）と検証（GitHub Actions）を行い、規則のずれを防ぐ。
標準ライブラリのみ。Python 3.8 以上。

成果物リポジトリ内の配置:
    builds/<build_id>/manifest.json
    builds/<build_id>/webgl/...        （Unity の WebGL 出力そのまま）

使い方:
    webgl_manifest.py create --build-dir DIR --build-id ID --source-repo OWNER/REPO \
        --source-commit SHA --unity-version VER [--built-at ISO8601]
    webgl_manifest.py verify --build-dir DIR [--expect-build-id ID] [--expect-source-repo OWNER/REPO]
        [--expect-source-commit SHA]

終了コード: 0 成功、1 検証失敗、2 使い方の誤り。
"""

from __future__ import annotations

import argparse
import datetime as _dt
import hashlib
import json
import os
import re
import stat
import sys
from pathlib import PurePosixPath

SCHEMA = "repet.webgl-manifest/1"
CONTENT_DIR = "webgl"
MANIFEST_NAME = "manifest.json"

# 公開を許可する拡張子（小文字）。Unity WebGL の非圧縮出力と標準テンプレートに必要なもの。
ALLOWED_EXTENSIONS = frozenset(
    {".html", ".js", ".wasm", ".data", ".css", ".png", ".ico", ".json", ".svg", ".jpg", ".jpeg", ".webp"}
)
MAX_FILE_BYTES = 50 * 1024 * 1024
MAX_TOTAL_BYTES = 200 * 1024 * 1024
MAX_FILES = 500

BUILD_ID_RE = re.compile(r"^[0-9]{8}T[0-9]{6}Z-[0-9a-f]{7,40}$")
COMMIT_RE = re.compile(r"^[0-9a-f]{40}$")
REPO_RE = re.compile(r"^[A-Za-z0-9_.-]+/[A-Za-z0-9_.-]+$")
PATH_SEGMENT_RE = re.compile(r"^[A-Za-z0-9_.@+-]+$")


class ManifestError(Exception):
    pass


def sha256_of(path: str) -> str:
    digest = hashlib.sha256()
    with open(path, "rb") as handle:
        for chunk in iter(lambda: handle.read(1024 * 1024), b""):
            digest.update(chunk)
    return digest.hexdigest()


def check_relative_path(rel: str) -> None:
    """公開パスとして安全か（相対・.. なし・許可文字・許可拡張子）。"""
    if not rel or rel.startswith("/") or "\\" in rel:
        raise ManifestError(f"不正なパス: {rel!r}")
    parts = PurePosixPath(rel).parts
    for part in parts:
        if part in (".", "..") or part.startswith(".") or not PATH_SEGMENT_RE.match(part):
            raise ManifestError(f"不正なパス要素: {rel!r}")
    ext = PurePosixPath(rel).suffix.lower()
    if ext not in ALLOWED_EXTENSIONS:
        raise ManifestError(f"許可されていない拡張子: {rel!r}")


def scan_content(content_root: str) -> dict:
    """content_root 以下の通常ファイルを列挙する。シンボリックリンク・特殊ファイルは拒否する。"""
    found = {}
    for current, dirs, files in os.walk(content_root, followlinks=False):
        for name in list(dirs):
            full = os.path.join(current, name)
            if os.path.islink(full):
                raise ManifestError(f"シンボリックリンクは許可されていません: {full}")
        for name in files:
            full = os.path.join(current, name)
            mode = os.lstat(full).st_mode
            if not stat.S_ISREG(mode):
                raise ManifestError(f"通常ファイル以外は許可されていません: {full}")
            rel = os.path.relpath(full, content_root).replace(os.sep, "/")
            check_relative_path(rel)
            found[rel] = full
    return found


def check_limits(sizes: dict) -> None:
    if not sizes:
        raise ManifestError("公開対象のファイルがありません")
    if len(sizes) > MAX_FILES:
        raise ManifestError(f"ファイル数が上限を超えています: {len(sizes)} > {MAX_FILES}")
    for rel, size in sizes.items():
        if size > MAX_FILE_BYTES:
            raise ManifestError(f"ファイルサイズが上限を超えています: {rel} ({size} bytes)")
    total = sum(sizes.values())
    if total > MAX_TOTAL_BYTES:
        raise ManifestError(f"合計サイズが上限を超えています: {total} bytes")
    if "index.html" not in sizes:
        raise ManifestError("index.html がありません")


def create(build_dir: str, build_id: str, source_repo: str, source_commit: str,
           unity_version: str, built_at: str | None = None) -> dict:
    if not BUILD_ID_RE.match(build_id):
        raise ManifestError(f"build_id の形式が不正です: {build_id!r}")
    if not REPO_RE.match(source_repo):
        raise ManifestError(f"source_repo の形式が不正です: {source_repo!r}")
    if not COMMIT_RE.match(source_commit):
        raise ManifestError(f"source_commit は 40 桁の小文字 16 進数が必要です: {source_commit!r}")
    if not build_id.endswith(source_commit[: len(build_id.rsplit("-", 1)[1])]):
        raise ManifestError("build_id の末尾がソースコミットと一致しません")

    content_root = os.path.join(build_dir, CONTENT_DIR)
    if not os.path.isdir(content_root):
        raise ManifestError(f"{CONTENT_DIR}/ がありません: {content_root}")
    if os.path.exists(os.path.join(build_dir, MANIFEST_NAME)):
        raise ManifestError("manifest.json は既に存在します（上書きしない）")
    extras = sorted(set(os.listdir(build_dir)) - {CONTENT_DIR})
    if extras:
        raise ManifestError(f"ビルドディレクトリに余分なものがあります: {extras}")

    files = scan_content(content_root)
    sizes = {rel: os.path.getsize(full) for rel, full in files.items()}
    check_limits(sizes)

    manifest = {
        "schema": SCHEMA,
        "build_id": build_id,
        "source": {"repository": source_repo, "commit": source_commit},
        "unity_version": unity_version,
        "built_at": built_at or _dt.datetime.now(_dt.timezone.utc).strftime("%Y-%m-%dT%H:%M:%SZ"),
        "builder": "muse",
        "content_dir": CONTENT_DIR,
        "files": [
            {"path": rel, "size": sizes[rel], "sha256": sha256_of(files[rel])}
            for rel in sorted(files)
        ],
    }
    with open(os.path.join(build_dir, MANIFEST_NAME), "x", encoding="utf-8") as handle:
        json.dump(manifest, handle, ensure_ascii=False, indent=2, sort_keys=True)
        handle.write("\n")
    return manifest


def verify(build_dir: str, expect_build_id: str | None = None, expect_source_repo: str | None = None,
           expect_source_commit: str | None = None) -> dict:
    manifest_path = os.path.join(build_dir, MANIFEST_NAME)
    if os.path.islink(manifest_path) or not os.path.isfile(manifest_path):
        raise ManifestError("manifest.json がありません")
    with open(manifest_path, encoding="utf-8") as handle:
        try:
            manifest = json.load(handle)
        except json.JSONDecodeError as error:
            raise ManifestError(f"manifest.json を解析できません: {error}") from error

    if not isinstance(manifest, dict) or manifest.get("schema") != SCHEMA:
        raise ManifestError(f"schema が {SCHEMA} ではありません")
    build_id = manifest.get("build_id")
    if not isinstance(build_id, str) or not BUILD_ID_RE.match(build_id):
        raise ManifestError("build_id が不正です")
    if os.path.basename(os.path.normpath(build_dir)) != build_id:
        raise ManifestError("ディレクトリ名と build_id が一致しません")
    if expect_build_id is not None and build_id != expect_build_id:
        raise ManifestError(f"build_id が指定と一致しません: {build_id} != {expect_build_id}")

    source = manifest.get("source")
    if not isinstance(source, dict):
        raise ManifestError("source がありません")
    repo, commit = source.get("repository"), source.get("commit")
    if not isinstance(repo, str) or not REPO_RE.match(repo):
        raise ManifestError("source.repository が不正です")
    if not isinstance(commit, str) or not COMMIT_RE.match(commit):
        raise ManifestError("source.commit が不正です")
    if expect_source_repo is not None and repo != expect_source_repo:
        raise ManifestError(f"source.repository が一致しません: {repo} != {expect_source_repo}")
    if expect_source_commit is not None and commit != expect_source_commit:
        raise ManifestError(f"source.commit が一致しません: {commit} != {expect_source_commit}")
    if manifest.get("content_dir") != CONTENT_DIR:
        raise ManifestError("content_dir が不正です")

    extras = sorted(set(os.listdir(build_dir)) - {CONTENT_DIR, MANIFEST_NAME})
    if extras:
        raise ManifestError(f"ビルドディレクトリに余分なものがあります: {extras}")

    entries = manifest.get("files")
    if not isinstance(entries, list):
        raise ManifestError("files がありません")
    listed = {}
    for entry in entries:
        if not isinstance(entry, dict):
            raise ManifestError("files の要素が不正です")
        rel, size, digest = entry.get("path"), entry.get("size"), entry.get("sha256")
        if not isinstance(rel, str):
            raise ManifestError("files[].path が不正です")
        check_relative_path(rel)
        if rel in listed:
            raise ManifestError(f"重複したパス: {rel}")
        if not isinstance(size, int) or size < 0 or isinstance(size, bool):
            raise ManifestError(f"files[].size が不正です: {rel}")
        if not isinstance(digest, str) or not re.fullmatch(r"[0-9a-f]{64}", digest):
            raise ManifestError(f"files[].sha256 が不正です: {rel}")
        listed[rel] = (size, digest)
    check_limits({rel: size for rel, (size, _) in listed.items()})

    actual = scan_content(os.path.join(build_dir, CONTENT_DIR))
    missing = sorted(set(listed) - set(actual))
    unlisted = sorted(set(actual) - set(listed))
    if missing:
        raise ManifestError(f"マニフェストにあるが存在しないファイル: {missing}")
    if unlisted:
        raise ManifestError(f"マニフェストにないファイル: {unlisted}")
    for rel, (size, digest) in listed.items():
        full = actual[rel]
        if os.path.getsize(full) != size:
            raise ManifestError(f"サイズが一致しません: {rel}")
        if sha256_of(full) != digest:
            raise ManifestError(f"SHA-256 が一致しません: {rel}")
    return manifest


def main(argv: list | None = None) -> int:
    parser = argparse.ArgumentParser(description=__doc__.splitlines()[0])
    sub = parser.add_subparsers(dest="command", required=True)
    c = sub.add_parser("create")
    c.add_argument("--build-dir", required=True)
    c.add_argument("--build-id", required=True)
    c.add_argument("--source-repo", required=True)
    c.add_argument("--source-commit", required=True)
    c.add_argument("--unity-version", required=True)
    c.add_argument("--built-at")
    v = sub.add_parser("verify")
    v.add_argument("--build-dir", required=True)
    v.add_argument("--expect-build-id")
    v.add_argument("--expect-source-repo")
    v.add_argument("--expect-source-commit")
    try:
        args = parser.parse_args(argv)
    except SystemExit as error:
        return 2 if error.code else 0

    try:
        if args.command == "create":
            manifest = create(args.build_dir, args.build_id, args.source_repo, args.source_commit,
                              args.unity_version, args.built_at)
        else:
            manifest = verify(args.build_dir, args.expect_build_id, args.expect_source_repo,
                              args.expect_source_commit)
    except ManifestError as error:
        print(f"ERROR: {error}", file=sys.stderr)
        return 1

    total = sum(entry["size"] for entry in manifest["files"])
    print(f"OK {args.command}: build_id={manifest['build_id']} source={manifest['source']['repository']}"
          f"@{manifest['source']['commit']} files={len(manifest['files'])} bytes={total}")
    return 0


if __name__ == "__main__":
    sys.exit(main())
