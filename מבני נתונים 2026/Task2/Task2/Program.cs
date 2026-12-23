using System;

namespace Task2
{
    internal class Program
    {
        static bool Compare(IntNode lst1, IntNode lst2)
        {
            if (lst1 == null && lst2 == null)
                return true;
            if (lst1 == null || lst2 == null)
                return false;
            if (lst1.getValue() != lst2.getValue())
                return false;
            return Compare(lst1.getNext(), lst2.getNext());
        }

        static bool Compare2(IntNode lst1, IntNode lst2)
        {
            IntNode cur1 = lst1;
            IntNode cur2 = lst2;
            while (cur1 != null && cur2 != null)
            {
                if (cur1.getValue() != cur2.getValue())
                    return false;
                cur1 = cur1.getNext();
                cur2 = cur2.getNext();
            }

            if (cur1 != null || cur2 != null)
                return false;
            return true;
        }

        static void Remove(IntNode lst, int value)
        {
            if (lst == null)
                return;
            if (lst.getValue() == value)
            {
                lst.setValue(lst.getNext().getValue());
                lst.setNext(lst.getNext().getNext());
                Remove(lst, value);
            }
            else
            {
                Remove(lst.getNext(), value);
            }
        }

        static void Remove(IntNode lst, int value, IntNode prev)
        {
            IntNode current = lst;
            IntNode previous = null;
            while (current != null)
            {
                if (current.getValue() == value)
                {
                    if (previous == null)
                    {
                        // Removing the head node
                        lst.setValue(current.getNext().getValue());
                        lst.setNext(current.getNext().getNext());
                        current = lst; // Move current to the new head
                    }
                    else
                    {
                        previous.setNext(current.getNext());
                        current = current.getNext(); // Move current to the next node
                    }
                }
                else
                {
                    previous = current;
                    current = current.getNext();
                }
            }
        }

        static void PrintList(IntNode lst)
        {
            if (lst == null)
                return;
            Console.Write(lst.getValue() + " ");
            PrintList(lst.getNext());
        }

        static void Main(string[] args)
        {
            IntNode lst1 = new IntNode(1, new IntNode(2, new IntNode(3)));
            IntNode lst2 = new IntNode(1, new IntNode(2, new IntNode(3)));
            IntNode lst3 = new IntNode(1, new IntNode(2, new IntNode(4)));
            Console.WriteLine("Comparing lst1 and lst2: " + Compare(lst1, lst2)); // True
            Console.WriteLine("Comparing lst1 and lst3: " + Compare(lst1, lst3)); // False

            IntNode lst4 = new IntNode(1, new IntNode(2, new IntNode(3, new IntNode(2, new IntNode(4)))));
            Remove(lst4, 2);
            PrintList(lst1); // will print 1 3 4
        }
    }
}
