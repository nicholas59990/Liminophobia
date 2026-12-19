VAR objective = ""

"Are you ready to pet me?"
"I promise I'll be gentle."

* [Yes] You slowly reach out.
    -> END

* [No] That's okay. I'll wait.
    ~ objective = "Find the gloves"
    -> END
