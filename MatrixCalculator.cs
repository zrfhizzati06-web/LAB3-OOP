using System;
public class MatrixCalculator
{
    private DimensionValidator validator;

    public MatrixCalculator()
    {
        validator = new DimensionValidator();
    }

    public Matrix add(Matrix A, Matrix B)
    {
        if (validator.validateMatrixAddition(A, B))
        {
            return A; 
        }
        throw new Exception("Incompatible matrix dimensions.");
    }
}