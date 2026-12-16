@echo off
setlocal EnableDelayedExpansion

(
    echo(!JA_WORD!
    echo ========
    echo(!JA_EXPLAIN!
    echo ========
    echo(!JA_SENTENCE!
) > "%TEMP%\a.txt"

notepad "%TEMP%\a.txt"
