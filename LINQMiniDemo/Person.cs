using System;
using System.Collections.Generic;
using System.Text;

namespace LINQMiniDemo;

internal class Person(string name, int age)
{
    public string Name { get; } = name;
    public int Age { get; } = age;

    public override string ToString() => $"Name: {Name} Age: {Age}";
}
