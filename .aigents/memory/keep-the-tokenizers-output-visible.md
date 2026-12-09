---
name: keep-the-tokenizers-output-visible
description: "JNTokenizer returns MeCab's tokens untouched; every correction belongs in the pre-processing stage with its own token types, so what the tokenizer said and what JAStudio made of it stay separate and comparable"
metadata:
  node_type: memory
  type: feedback
  originSessionId: 8277b88c-012d-4d00-b8d9-e5a4f44f61b5
  modified: 2026-11-13T04:10:06.875Z
---

What MeCab gives JAStudio and what JAStudio then does with it must stay separate and comparable, visible in the code
through differing types. The tokenizer layer (`JNTokenizer`) only translates MeCab's tokens; every correction or split
lives in the pre-processing stage, producing its own token types that record the tokens they came from, and the
sentence breakdown's edit view shows the tokenizer's tokens beside the pre-processed ones.

**Why:** Magnus, 2026-11-13, after Claude had put the ら抜き and volitional splits into `JNTokenizer`, beside an older
correction, each returning JNTokens indistinguishable from MeCab's: "I think it is really important to keep what MeCab
gives us, and what we then do with it separate and comparable, and visible in the code through differing types or
datastructures". The edit view's "Unprocessed Tokens" table showed the corrected tokens as MeCab's, and wasn't shown at
all when only the tokenizer-level corrections had changed anything. He agreed to moving every correction into the
pre-processing stage ("Amen. Please do that first thing").

**How to apply:** never correct tokens in the tokenizer layer. A new correction is a pre-processing step with a token
type of its own. And the pre-processing stage itself is for what the parsing rules can't do sanely
([[split-uncertain-meanings-into-disambiguated-vocab]]).
