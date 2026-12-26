#!/bin/sh
# يختبر المنطق المستقل عن Unity (يتطلب Mono: mcs)
set -e
cd "$(dirname "$0")/.."
mcs -out:/tmp/zb_tests.exe Assets/_Project/Scripts/Logic/*.cs Assets/_Project/Tests/EditMode/LogicChecks.cs tools/TestRunner.cs
mono /tmp/zb_tests.exe
python3 tools/check_project.py
