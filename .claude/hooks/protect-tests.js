// PreToolUse hook: any change to the test project (Store.Tests) needs the user's approval.
// The tests check the code, so the code must not "fix" a failure by changing the tests.
// Returning permissionDecision "ask" shows the user a permission prompt instead of blocking.

const TEST_FOLDER = /store\.tests([\\/]|\b)/i;

// Shell commands that can create, change, move or delete files
const SHELL_WRITE = new RegExp(
  [
    "set-content", "add-content", "out-file", "new-item", "remove-item",
    "move-item", "copy-item", "rename-item", "clear-content",
    "\\bsed\\s+-i", "\\brm\\b", "\\bmv\\b", "\\bcp\\b", "\\btee\\b",
    "\\bdel\\b", "\\bren\\b", "\\btouch\\b",
    "\\brmdir\\b", "\\brd\\b", "\\berase\\b", "\\bri\\b",  // other delete commands and aliases
    "dotnet\\s+(add|remove)",                             // changes the test project's packages/references
    "git\\s+(checkout|restore|rm|mv|reset|stash|apply)",
    "(?<![0-9&])>(?!&)",                       // redirect into a file, not 2>&1
    "writealltext|writealllines|appendalltext" // .NET file writes
  ].join("|"),
  "i"
);

function askUser(reason) {
  const decision = {
    hookSpecificOutput: {
      hookEventName: "PreToolUse",
      permissionDecision: "ask",
      permissionDecisionReason:
        `This action changes the test project (Store.Tests): ${reason}. ` +
        "Tests should not be changed to make them pass. Allow only if you want this test change."
    }
  };
  process.stdout.write(JSON.stringify(decision));
  process.exit(0);
}

let input = "";
process.stdin.setEncoding("utf8");
process.stdin.on("data", chunk => (input += chunk));
process.stdin.on("end", () => {
  let payload;
  try {
    payload = JSON.parse(input);
  } catch {
    process.exit(0); // unreadable input: don't block unrelated work
  }

  const tool = payload.tool_name || "";
  const toolInput = payload.tool_input || {};

  if (["Write", "Edit", "MultiEdit", "NotebookEdit"].includes(tool)) {
    const filePath = toolInput.file_path || toolInput.notebook_path || "";
    if (TEST_FOLDER.test(filePath)) askUser(`${tool} on ${filePath}`);
  }

  if (tool === "Bash" || tool === "PowerShell") {
    const command = toolInput.command || "";
    if (TEST_FOLDER.test(command) && SHELL_WRITE.test(command)) {
      askUser(`shell command: ${command}`);
    }
  }

  process.exit(0);
});
