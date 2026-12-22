# contributing 
feel free to make a pr with something! i really need experience working with other people on these things honestly. hopefully my code isn't too unreadable.

## style guidelines
the general rule for this one to just try to be consistent with the rest of the codebase. i would recommend looking around a bit to see what i mean by this.

the really important things are
- newline braces are evil.
- spaces should not go before the parentheses on if/for/while/switch/etc statements.
- anything that's public or protected is PascalCase.
- anything that's private is camelCase.

the less important things (but still important) are
- use empty lines to separate blocks of code into distinct "concepts."
    - this one is very subjective, but almost any file in this codebase should have a good example.
- ternary expressions and expression bodied functions put their operators at the very start of a new line in most cases.
- please use the var keyword instead of explicitly declaring the type.
    - if you need to explicitly declare the type, please use ``default(TypeName)``.

## GooberHelper-specific things
you should try to avoid manually hooking things. you can add the ``[OnHook]`` or ``[ILHook]`` attribute to any method to automatically hook it based on the method name. examples of this can be found throughout the entire codebase.

when adding an option, the bare minimum list of files you need to modify is
- Options/OptionsManager.OptionsEnum.cs
- Dialog/*.txt
- Loenn/libraries/options.lua (read the comment in here)
- the file containing the option ofc

have fun (?) contributing!!! ⸜(｡˃ ᵕ ˂ )⸝♡