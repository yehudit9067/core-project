#!/usr/bin/env bash
# Fails the build if any NuGet package has a known vulnerability.
# dotnet list package --vulnerable always exits 0, so we parse its output.
set -euo pipefail

output="$(dotnet list package --vulnerable --include-transitive 2>&1)"
echo "$output"

if echo "$output" | grep -qi "has the following vulnerable packages"; then
  echo "::error::Vulnerable NuGet packages detected."
  exit 1
fi

echo "No vulnerable packages found."
