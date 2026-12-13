"""webgl_manifest.py のテスト（標準ライブラリの unittest）。

実行: python3 -m unittest discover -s tools/pages -p 'test_*.py'
"""

import json
import os
import shutil
import sys
import tempfile
import unittest

sys.path.insert(0, os.path.dirname(__file__))
import webgl_manifest as wm  # noqa: E402

COMMIT = "0123456789abcdef0123456789abcdef01234567"
BUILD_ID = "20261213T090000Z-0123456"
REPO = "sst030164/cc-repet"


class ManifestTestBase(unittest.TestCase):
    def setUp(self):
        self.tmp = tempfile.mkdtemp()
        self.build = os.path.join(self.tmp, BUILD_ID)
        content = os.path.join(self.build, "webgl")
        os.makedirs(os.path.join(content, "Build"))
        os.makedirs(os.path.join(content, "TemplateData"))
        self.files = {
            "index.html": b"<html></html>",
            "Build/web.loader.js": b"loader",
            "Build/web.framework.js": b"framework",
            "Build/web.wasm": b"\x00asm",
            "Build/web.data": b"data",
            "TemplateData/style.css": b"body{}",
            "TemplateData/favicon.ico": b"ico",
        }
        for rel, data in self.files.items():
            with open(os.path.join(content, rel), "wb") as handle:
                handle.write(data)

    def tearDown(self):
        shutil.rmtree(self.tmp)

    def create(self, **overrides):
        args = dict(build_dir=self.build, build_id=BUILD_ID, source_repo=REPO, source_commit=COMMIT,
                    unity_version="6000.3.10f1", built_at="2026-12-13T09:00:00Z")
        args.update(overrides)
        return wm.create(**args)

    def content_path(self, rel):
        return os.path.join(self.build, "webgl", rel)


class CreateTests(ManifestTestBase):
    def test_create_lists_all_files_sorted(self):
        manifest = self.create()
        paths = [entry["path"] for entry in manifest["files"]]
        self.assertEqual(sorted(self.files), paths)
        self.assertEqual(manifest["source"], {"repository": REPO, "commit": COMMIT})

    def test_refuses_to_overwrite(self):
        self.create()
        with self.assertRaises(wm.ManifestError):
            self.create()

    def test_rejects_bad_commit(self):
        with self.assertRaises(wm.ManifestError):
            self.create(source_commit="abc")

    def test_rejects_build_id_not_matching_commit(self):
        os.rename(self.build, os.path.join(self.tmp, "20261213T090000Z-fffffff"))
        self.build = os.path.join(self.tmp, "20261213T090000Z-fffffff")
        with self.assertRaises(wm.ManifestError):
            self.create(build_id="20261213T090000Z-fffffff")

    def test_rejects_disallowed_extension(self):
        with open(self.content_path("Build/run.sh"), "wb") as handle:
            handle.write(b"#!/bin/sh")
        with self.assertRaises(wm.ManifestError):
            self.create()

    def test_rejects_hidden_file(self):
        with open(self.content_path(".env.json"), "wb") as handle:
            handle.write(b"{}")
        with self.assertRaises(wm.ManifestError):
            self.create()

    def test_rejects_symlink(self):
        os.symlink("/etc/hostname", self.content_path("link.json"))
        with self.assertRaises(wm.ManifestError):
            self.create()

    def test_requires_index_html(self):
        os.remove(self.content_path("index.html"))
        with self.assertRaises(wm.ManifestError):
            self.create()

    def test_rejects_extra_top_level_entry(self):
        with open(os.path.join(self.build, "notes.txt"), "w") as handle:
            handle.write("x")
        with self.assertRaises(wm.ManifestError):
            self.create()


class VerifyTests(ManifestTestBase):
    def setUp(self):
        super().setUp()
        self.create()

    def test_verify_ok(self):
        manifest = wm.verify(self.build, BUILD_ID, REPO, COMMIT)
        self.assertEqual(manifest["build_id"], BUILD_ID)

    def test_detects_modified_content(self):
        with open(self.content_path("Build/web.wasm"), "wb") as handle:
            handle.write(b"\x00asX")  # 同じサイズで内容だけ変える
        with self.assertRaisesRegex(wm.ManifestError, "SHA-256"):
            wm.verify(self.build)

    def test_detects_unlisted_file(self):
        with open(self.content_path("TemplateData/extra.png"), "wb") as handle:
            handle.write(b"png")
        with self.assertRaisesRegex(wm.ManifestError, "マニフェストにない"):
            wm.verify(self.build)

    def test_detects_missing_file(self):
        os.remove(self.content_path("Build/web.data"))
        with self.assertRaisesRegex(wm.ManifestError, "存在しない"):
            wm.verify(self.build)

    def test_detects_commit_mismatch(self):
        with self.assertRaises(wm.ManifestError):
            wm.verify(self.build, expect_source_commit="f" * 40)

    def test_detects_repo_mismatch(self):
        with self.assertRaises(wm.ManifestError):
            wm.verify(self.build, expect_source_repo="someone/else")

    def test_detects_build_id_dir_mismatch(self):
        renamed = os.path.join(self.tmp, "20261213T090001Z-0123456")
        os.rename(self.build, renamed)
        with self.assertRaises(wm.ManifestError):
            wm.verify(renamed)

    def test_rejects_traversal_in_manifest(self):
        path = os.path.join(self.build, "manifest.json")
        with open(path, encoding="utf-8") as handle:
            manifest = json.load(handle)
        manifest["files"][0]["path"] = "../manifest.json"
        with open(path, "w", encoding="utf-8") as handle:
            json.dump(manifest, handle)
        with self.assertRaises(wm.ManifestError):
            wm.verify(self.build)

    def test_rejects_extra_top_level_entry(self):
        with open(os.path.join(self.build, "extra.html"), "w") as handle:
            handle.write("x")
        with self.assertRaises(wm.ManifestError):
            wm.verify(self.build)

    def test_cli_exit_codes(self):
        self.assertEqual(0, wm.main(["verify", "--build-dir", self.build]))
        self.assertEqual(1, wm.main(["verify", "--build-dir", self.build, "--expect-source-commit", "a" * 40]))
        self.assertEqual(2, wm.main(["verify"]))


if __name__ == "__main__":
    unittest.main()
