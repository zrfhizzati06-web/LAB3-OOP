using System;
class Program
{
    static void Main(string[] args)
    {
        InputHandler handler = new InputHandler();
        MatrixRepository matrixRepo = new MatrixRepository();
        MatrixCalculator calc = new MatrixCalculator();

        Console.WriteLine("Matrix A");
        Matrix a = handler.inputMatrix();
        
        Console.WriteLine("\nMatrix B");
        Matrix b = handler.inputMatrix();

        matrixRepo.addMatrix(a);
        matrixRepo.addMatrix(b);

        try 
        {
            Matrix result = calc.add(a, b);
            Console.WriteLine("\nResult:");
            result.display();
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }
}