Explicación del problema

El problema consiste en crear un sistema en C# que pueda realizar operaciones matemáticas (sumar, restar, multiplicar y dividir) de forma dinámica, sin usar estructuras condicionales tradicionales como if o switch para decidir qué operación ejecutar.

La idea principal es que el programa sea:

Flexible → que pueda cambiar la operación fácilmente
Escalable → que permita agregar nuevas operaciones sin modificar mucho el código
Organizado → separando la lógica de ejecución

Definición de delegados
Un delegado en C# es un tipo que permite almacenar la referencia de un método. Es como una variable que puede “apuntar” a una función.
En otras palabras:
Un delegado es una forma de tratar métodos como si fueran datos, pudiendo asignarlos, pasarlos y ejecutarlos dinámicamente.
Ejemplo simple:
public delegate int Operacion(int a, int b);

¿Por qué usar delegados en vez de llamar métodos directamente?

Usar delegados tiene varias ventajas importantes:
✅ 1. Flexibilidad
Permite cambiar qué método se ejecuta en tiempo de ejecución sin modificar el código principal.
✅ 2. Evita condicionales
No necesitas usar muchos if o switch, lo que hace el código más limpio.
✅ 3. Escalabilidad
Si agregas nuevas operaciones, solo las registras sin cambiar la lógica principal.
✅ 4. Mejor organización
Se separa la lógica de selección de la lógica de ejecución.
👉 En pocas palabras:
Los delegados hacen que el programa sea más dinámico y profesional

Cómo se implementaron en el proyecto (pasos)
🔹 Paso 1: Crear el delegado
public delegate double Operacion(int a, int b);
🔹 Paso 2: Crear los métodos
public static double Sumar(int a, int b) => a + b;
public static double Restar(int a, int b) => a - b;
public static double Multiplicar(int a, int b) => a * b;
public static double Dividir(int a, int b) => (double)a / b;

Paso 3: Crear un diccionario
Se usa un Dictionary para asociar la opción con el método:
Dictionary<string, Operacion> operaciones = new Dictionary<string, Operacion>()
{
    { "1", Sumar },
    { "2", Restar },
    { "3", Multiplicar },
    { "4", Dividir }
};
🔹 Paso 4: Selección del usuario
El usuario elige la operación:
string opcion = Console.ReadLine();

Paso 5: Asignación dinámica del delegado
Operacion op = operaciones[opcion];
🔹 Paso 6: Ejecución
double resultado = op(a, b);
