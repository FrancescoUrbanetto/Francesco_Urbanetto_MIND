using System;
using System.Collections.Generic;
using System.Collections;
using System.Text;

namespace Snake
{
    internal class ChainedList
    {
        public ListElement first;

        public void Add(int value)
        {
            var last = GetLast();

            var newElement = new ListElement
            {
                value = value
            };

            last.next = newElement;
        }

        public void RemoveFrom(int index)
        {
            var element = first;
            for (int i = 0; i < index - 1; i++)
            {
                element = element.next;
            }

            element.next = null;
        }

        public ListElement GetLast()
        {
            ListElement element = first;
            while (element.next != null)
            {
                element = element.next;
            }
            return element;
        }

    }

    class ListElement
    {
        public int value;

        public ListElement next;
    }
}
