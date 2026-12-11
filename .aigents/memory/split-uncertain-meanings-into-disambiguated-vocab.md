---
name: split-uncertain-meanings-into-disambiguated-vocab
description: "when match-conditions can't tell a word's meanings apart reliably, keep the meanings in separate disambiguated vocab, each ordering its meanings by what its match-configuration makes likely; prefer parsing rules over tokenizer changes"
metadata:
  node_type: memory
  type: feedback
  originSessionId: 8277b88c-012d-4d00-b8d9-e5a4f44f61b5
  modified: 2026-11-13T04:10:01.817Z
---

When a word's matches can't be told apart reliably by the match-conditions, such as だって ("but", "even", or the copula
だ + the quoting って), Magnus keeps its meanings in several vocab with the same question, told apart by disambiguation, and
orders each vocab's meanings so that the one most likely for that vocab's match-configuration comes first rather than last.
People use the language creatively: a だって after whitespace can still be a quoted だ, so a vocab is made "very accurate"
only when its matches clearly are.

**Why:** Magnus, 2026-11-13, on the sentence-initial conjunction だって after the switch to UniDic: "unless the matches
makes it very clear that the vocab is very accurate, I often keep most of the meanings in different disambiguated vocab,
and just reorder them so that the most likely to occur for this match configuration comes first instead of last".

**How to apply:**
- Reach for the parsing rules first: match-conditions (such as a condition on the following token's base form, which
  main has), a vocab per meaning, compounds such as って思う. Never change the tokenizer's output as the first tool:
  JAStudio's pre-processing stage is for what the parsing rules can't do sanely, and the tokenizer's own output stays
  untouched and visible ([[keep-the-tokenizers-output-visible]]).
- When proposing a match-configuration for an ambiguous word, propose the split into disambiguated vocab with reordered
  meanings, rather than one vocab with conditions that try to be exact.
