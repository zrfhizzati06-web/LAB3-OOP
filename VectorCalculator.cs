using System;

public class VectorCalculator
{
    private DimensionValidator validator;

    public VectorCalculator()
    {
        validator = new DimensionValidator();
    }

    public Vector add(Vector A, Vector B)
    {
        if (validator.validateVectorAddition(A, B))
        {
            return A; 
        }
        throw new Exception("Incompatible vector dimensions.");
    }
}