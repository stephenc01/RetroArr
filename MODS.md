# RetroArr fork changes and NAS review

Reviewed 2026-11-28. The fork publishes its NAS image from `main`. RetroArrNAS was reviewed at `2038b82` against our shared upstream base `620df7c` (v1.0.240). The NAS fork adds 130 non-merge commits and changes 151 files. Review individual behaviors before bringing them into this branch. [RetroArrNAS diff from the shared base](https://github.com/dviree/RetroArrNAS/compare/620df7c...2038b82)

## Our changes

| Change | Status |
| --- | --- |
| Manual release search categories | `5673396` uses Console (`1000`) for known consoles, PC categories for Computer and Special, and a broad fallback for Unknown. Switch and PS4 drop unrelated category IDs. [Upstream PR #18](https://github.com/RiDDiX/RetroArr/pull/18) was open when reviewed. |
| ROMsGames search | `8756c1c` replaces the original single-title link from `44cc7c8`. Manual search checks supported consoles for an exact normalized title and console match, then shows the matching browser link. A miss or timeout falls through to other indexers. [Search provider](src/RetroArr.Core/Indexers/RomsGamesSearch.cs) |
| Browser ROM upload | [Fork PR #5](https://github.com/stephenc01/RetroArr/pull/5) adds a Files-tab upload for supported raw ROMs up to 64 MiB. It uses the selected game and the existing no-overwrite importer. |
| Reverse-proxy authentication | `34ecd61` lets a trusted proxy inject `X-Api-Key` on API requests. Bootstrap confirms the valid header and the browser skips the prompt without receiving or storing the key. [Proxy configuration](README.md#installation) |
| Fork container build | The fork workflow runs only on `main`, defaults to AMD64, and skips QEMU unless ARM64 is enabled. Set the fork's Actions variable `RETROARR_INCLUDE_ARM64=true` to add ARM64. The NAS image tag is `ghcr.io/stephenc01/retroarr:romsgames`. [Fork workflow](.github/workflows/fork-docker.yml) |
| Exact-title import matching | Adapted the [RetroArrNAS title fix](https://github.com/dviree/RetroArrNAS/commit/bf5ae20). The [post-download processor](src/RetroArr.Core/Download/PostDownloadProcessor.cs) uses the exact normalized title for folder naming and IGDB metadata when available, with the original ranking as fallback. |

## Deferred RetroArrNAS changes

The exact-title import fix above is the only RetroArrNAS change adopted so far. Keep the following ideas as references for future work.

| Candidate | Recommendation |
| --- | --- |
| Hardlinks and reflinks across NAS mounts | **Measure first.** Our mover already tries a hardlink before copying. If the NAS is doubling storage for seeded imports, test both paths on the actual container mounts. The NAS fork translates paths through a shared mount and tries a Linux copy-on-write clone before ordinary copy. Keep any shared mount opt-in and verify fallback, partial destination cleanup, and that the seeded source stays intact. [Our file mover](src/RetroArr.Core/IO/FileMoverService.cs) · [Shared mount (`6a55ff6`)](https://github.com/dviree/RetroArrNAS/commit/6a55ff6) · [Reflink fallback (`0bde4f9`)](https://github.com/dviree/RetroArrNAS/commit/0bde4f9) |
| Import from a watch folder | **Consider if we want RetroArr to ingest external downloads.** The NAS fork routes local files through the download tracker, waits for extraction to settle, and retries failed imports while the source exists. Start with a copy-only folder and prove that growing or partially extracted trees are skipped, including files that retain old archive timestamps. Validate duplicate handling and restart recovery before enabling source retirement. [Watch-folder client (`15c05c8`)](https://github.com/dviree/RetroArrNAS/commit/15c05c8) · [Retry and RAR volume fix](https://github.com/dviree/RetroArrNAS/commit/c89b9e4) · [In-progress unpack protection (`8122f3e`)](https://github.com/dviree/RetroArrNAS/commit/8122f3e) |
| Locked RAR and 7z extraction | **Adapt if we encounter these archives.** Our archive service opens RAR and 7z without a password. The NAS fork has real fixtures for solid archives, encrypted headers, and multiple volumes. Start by reproducing the archives we receive, including `part01.rar`, then add support for explicitly configured passwords and redact them from logs. [Our archive service](src/RetroArr.Core/IO/ArchiveService.cs) · [NAS locked-archive tests (`58e41b1`)](https://github.com/dviree/RetroArrNAS/commit/58e41b1) |
| Relink missing games after a move | **Evaluate as a separate library fix.** The NAS job updates the database only for an unambiguous candidate and leaves the files in place. If we adopt it, use RetroArr's existing scanner and platform IDs, with tests for ambiguous and cross-platform matches. [NAS relinker](https://github.com/dviree/RetroArrNAS/commit/b421bad) |
| Import audit log and source retirement | **Borrow the audit idea before changing file handling.** Logging what was copied, moved, or trashed would help diagnose NAS imports. The fork also changes trash layout, adds recurring cleanup, and applies its own retention and file-action policy. Treat those as separate changes and verify restore and existing trash entries before adopting any of them. [File audit (`2596098`)](https://github.com/dviree/RetroArrNAS/commit/2596098) · [Trash layout](https://github.com/dviree/RetroArrNAS/commit/f236547) · [Empty-folder cleanup](https://github.com/dviree/RetroArrNAS/commit/993b2b8) |

## Leave in RetroArrNAS for now

- PlayStation package rebuilding, Switch merging, and the PS5 compression and folder layout rules carry platform-specific assumptions and add tools to the Docker image. Revisit individual features when we have a matching import requirement and fixtures. [NAS Dockerfile](https://github.com/dviree/RetroArrNAS/blob/2038b82/Dockerfile) · [NAS pipeline snapshot](https://github.com/dviree/RetroArrNAS/blob/2038b82/SNAPSHOT.md)
- AI-assisted naming and changing the default PC folder from `windows` to `pc` would change established library behavior. The exact-title matching fix can be adopted independently. [NAS import code](https://github.com/dviree/RetroArrNAS/blob/2038b82/src/RetroArr.Core/Download/PostDownloadProcessor.cs) · [PC folder change](https://github.com/dviree/RetroArrNAS/commit/b459293)
- RetroArrNAS's monitored search change excludes its watch-folder client from grab dispatch. It provides no replacement for our manual category fix or ROMsGames search. [NAS monitored search](https://github.com/dviree/RetroArrNAS/blob/2038b82/src/RetroArr.Core/Search/MonitoredGameSearchService.cs)

The remaining RetroArrNAS candidates were reviewed in source. Their tests and NAS filesystem behavior were not run.
