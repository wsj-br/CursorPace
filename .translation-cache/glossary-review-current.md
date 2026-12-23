# Glossary review

This is the current project-wide glossary review. Historical `glossary-review-*.md` snapshots are left unchanged.

- Open segments: 0
- Open labels: 0
- Acknowledged labels: 0
- Decisions that need review: 0

An acknowledgement silences one false positive for the exact document, locale, source, translation, and expected term.
A correction stores approved wording for one segment. Neither action creates a `glossary.labelCheckSkips` rule.
Leave uncertain cases open. A passing check resolves automatically.
If you cannot read every target language, run `ai-i18n-tools glossary-review check` to ask a model to classify each open warning. Pass `--model <id>` to review with one model. The check acknowledges model-confirmed false positives and leaves true positives and unsure cases open.

No open glossary-label issues.

