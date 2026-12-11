using System;
int[,] matrica ={   {12, 35,  7, 24, 18},
                    {43,  9, 56, 21, 33},
                    {15, 62, 11, 48, 27},
                    {39, 14, 75,  6, 51},
                    {22, 81, 30, 17, 44}
                };
int shuma = 0;
for(int i = 0; i < matrica.GetLength(0); i++)
{
    for(int j = 0; j < matrica.GetLength(1); j++)
    {
        shuma += matrica[i,j];
    }
}
Console.WriteLine("Shuma e matrices eshte: " + shuma);

    