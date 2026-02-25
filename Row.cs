using System;

public class Row
{
    private double[] values;

    public Row(int length)
    {
        values = new double[length];
    }

    public double getValue(int j)
    {
        return values[j];
    }

    public void setValue(int j, double value)
    {
        values[j] = value;
    }

    public int length()
    {
        return values.Length;
    }
}