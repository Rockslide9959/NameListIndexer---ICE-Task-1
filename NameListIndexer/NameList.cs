using System;
using System.Collections.Generic;

public class NameList
{
    private List<string> names = new List<string>();

    public string this[int index]
    {
        get
        {
            if (index >= 0 && index < names.Count)
            {
                return names[index];
            }
            else
            {
                return "Name not found";
            }
        }
        set
        {
            if (index >= 0)
            {
                if (index < names.Count)
                {
                    names[index] = value; // Update existing
                }
                else
                {
                    // Fill with empty strings if needed
                    while (names.Count < index)
                    {
                        names.Add(string.Empty);
                    }
                    names.Add(value); // Add new
                }
            }
        }
    }

    public int Count => names.Count;
}
