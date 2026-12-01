# Contributing to MarkMello

Read [AGENTS.md](AGENTS.md) before making changes. It contains the project's engineering, design, verification, and commit rules.

## Discuss and claim new features

1. Search [GitHub Discussions: Ideas](https://github.com/dartdavros/MarkMello/discussions/categories/ideas) for an existing proposal. If you have a new idea, start a discussion in that category. GitHub Issues are for bug reports.
2. Discuss the proposal there and get explicit approval from a maintainer before implementing the feature.
3. Check the approved discussion for anyone already working on the feature. If it is available, comment in that same discussion before starting and say that you are taking it on. This lets others know who is working on it.
4. Link to the approved discussion from your pull request. For a bug fix, link to the bug report if one exists.

## Engineering and design

- Follow KISS, DRY, the single-responsibility principle (SRP), and separation of concerns. Keep the solution simple and reuse existing project components and patterns when they fit.
- Avoid god files and components. Keep page components focused on composition and move subviews, state, and data or model logic into focused modules. Split a UI component when it mixes those responsibilities or grows beyond roughly 180 lines. If your change takes a file beyond roughly 300 lines, extract the separate responsibilities before submitting it.
- Follow the approved design and project documentation for layout, copy, icons, animation, and interaction states. Ask a maintainer to resolve design gaps and approve deviations before implementing them.

## Tests and verification

- Add a regression test for every bug fix and every change to existing behavior. For a bug fix, the test should reproduce the bug before the fix and pass after it. Add tests for the significant behavior introduced by a new feature.
- For code changes, build the project and run the tests that cover the changed code and directly affected scenarios. For small visual adjustments, build only when a maintainer requests it. Run the full test suite for a release or at a maintainer's request.
- Verify UI changes visually in the running application using the documented local setup. Use a browser for browser-based UI. Get maintainer approval before substituting mock services, temporary servers, or test data for the real environment.
- In your pull request, describe the change and report which checks you ran and any verification limitations. Follow the [commit message format](.agents/GitCommitMessages.md) and [emoji table](.agents/GitCommitEmoji.md).
