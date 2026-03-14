using System;

class Program
{
    static void Main(string[] args)
    { 
        string[] nombres = {
            "Pablo", "Karla", "Alejandra", "Kevín", "José", "Melvin", "Ian", "Andres", "Josue", "Julian",
            "Andrea", "Angel", "Estuardo", "Felipe", "Carlolina", "Roberto", "Kelly", "Leonel", "Arturo", "Luis"
        };

        double[] notas = {
            85.5, 92.0, 78.0, 65.5, 95.0, 88.5, 72.0, 90.0, 81.0, 70.0,
            96.5, 60.0, 84.0, 77.5, 93.0, 68.5, 89.0, 82.5, 75.0, 91.0
        };

        double suma = 0;
        double maxNota = double.MinValue;
        double minNota = double.MaxValue;
        string mejorEstudiante = "";
        string peorEstudiante = "";

        for (int i = 0; i < notas.Length; i++)
        {
            suma += notas[i];

            if (notas[i] > maxNota)
            {
                maxNota = notas[i];
                mejorEstudiante = nombres[i];
            }

            if (notas[i] < minNota)
            {
                minNota = notas[i];
                peorEstudiante = nombres[i];
            }
        }

        double promedio = suma / notas.Length;

        Console.WriteLine("Resultados");
        Console.WriteLine("Nota promedio: " + promedio);
        Console.WriteLine("Nota más alta: " + maxNota + " Estudiante: " + mejorEstudiante);
        Console.WriteLine("Nota mínima: " +  minNota + " Estudiante: " + peorEstudiante);

    }
}