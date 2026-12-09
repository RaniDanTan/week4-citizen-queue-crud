# Week 7-8 UAT Findings

- **Data Used:** Synthetic/fictional test data only (no real personal records or passwords).
- **Goal Given to Tester:** Log in, add a queue entry with priority 1-4, update or delete an entry, and export CSV.

| Finding ID | What Happened / Observation | Severity | Action Taken | Retest Status | Evidence |
| --- | --- | --- | --- | --- | --- |
| UAT-01 | Tester looked for a delete confirmation prompt | Low | Noted as UI improvement for future update | Noted | Tester observation |
| UAT-02 | Tester checked CSV output and saw delimiter/formatting difference in Excel | Medium | Checked raw text in Notepad / used Data > From Text/CSV | Tested | CSV/Notepad check |
