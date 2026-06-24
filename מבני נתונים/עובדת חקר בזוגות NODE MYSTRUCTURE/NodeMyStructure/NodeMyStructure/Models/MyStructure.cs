using System;

public class MyStructure<T>
{
    private Node<T> first;

    public MyStructure()
    {
        this.first = null;
    }

    public bool IsEmpty()
    {
        return this.first == null;
    }

    public void Push(T x)
    {
        this.first = new Node<T>(x, this.first);
    }

    public T Pop()
    {
        if (this.first == null)
            throw new InvalidOperationException("Structure is empty");

        T x = this.first.GetValue();
        this.first = this.first.GetNext();
        return x;
    }

    public T Top()
    {
        if (this.first == null)
            throw new InvalidOperationException("Structure is empty");

        return this.first.GetValue();
    }

    public override string ToString()
    {
        string str = "[";
        Node<T> pos = this.first;
        while (pos != null)
        {
            str += pos.GetValue().ToString();
            if (pos.GetNext() != null)
                str += " , ";
            pos = pos.GetNext();
        }
        str += "]";
        return str;
    }
}