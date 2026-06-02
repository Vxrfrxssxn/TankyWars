#!/usr/bin/env bash
# Configure Git to use Unity's Smart Merge tool (UnityYAMLMerge) for *.unity / *.prefab
# conflicts. Run this ONCE per machine after cloning. It edits your *local* git config only.
#
# It auto-detects the UnityYAMLMerge binary that ships inside every Unity install. If your
# Unity lives somewhere unusual, set UNITY_YAML_MERGE to its full path before running.
set -euo pipefail

find_tool() {
  if [[ -n "${UNITY_YAML_MERGE:-}" && -x "${UNITY_YAML_MERGE}" ]]; then
    echo "${UNITY_YAML_MERGE}"; return 0
  fi
  local candidates=()
  case "$(uname -s)" in
    Darwin)
      # Unity Hub installs: /Applications/Unity/Hub/Editor/<version>/Unity.app/...
      while IFS= read -r p; do candidates+=("$p"); done < <(
        find /Applications/Unity -name UnityYAMLMerge -type f 2>/dev/null || true)
      ;;
    *) # Linux / Git-Bash on Windows
      while IFS= read -r p; do candidates+=("$p"); done < <(
        find "$HOME" /opt /c/Program\ Files 2>/dev/null -name 'UnityYAMLMerge*' -type f || true)
      ;;
  esac
  if [[ ${#candidates[@]} -gt 0 ]]; then
    # Pick the newest by path (highest version usually sorts last)
    printf '%s\n' "${candidates[@]}" | sort | tail -1
    return 0
  fi
  return 1
}

TOOL="$(find_tool || true)"
if [[ -z "${TOOL}" ]]; then
  echo "✗ Could not find UnityYAMLMerge automatically."
  echo "  Find it inside your Unity install (…/Unity.app/Contents/Tools/UnityYAMLMerge on macOS,"
  echo "  …\\Editor\\Data\\Tools\\UnityYAMLMerge.exe on Windows), then run:"
  echo "    UNITY_YAML_MERGE=/full/path/to/UnityYAMLMerge ./setup-unity-merge.sh"
  exit 1
fi

echo "✓ Using UnityYAMLMerge at: ${TOOL}"
git config merge.unityyamlmerge.name "Unity SmartMerge"
git config merge.unityyamlmerge.driver "'${TOOL}' merge -p \"\$BASE\" \"\$REMOTE\" \"\$LOCAL\" \"\$MERGED\""
git config merge.unityyamlmerge.recursive binary
echo "✓ Git is now configured to use Unity Smart Merge for *.unity and *.prefab conflicts."
