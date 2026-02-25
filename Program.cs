using System.Reflection;
namespace RuntimeApp
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter class name:");
            string className = Console.ReadLine();
            Type type = Type.GetType("RuntimeApp." + className);
            if (type == null)
            {
                Console.WriteLine("Class not found");
                return;
            }
            ConstructorInfo[] constructors = type.GetConstructors();
            Console.WriteLine("Constructors:");
            for (int i = 0; i < constructors.Length; i++)
            {
                Console.WriteLine(i + " - " + constructors[i]);
            }
            Console.WriteLine("Choose constructor index:");
            int index = int.Parse(Console.ReadLine());
            ConstructorInfo chosenConstructor = constructors[index];
            ParameterInfo[] parameters = chosenConstructor.GetParameters();
            object[] constructorValues = new object[parameters.Length];
            for (int i = 0; i < parameters.Length; i++)
            {
                Console.WriteLine("Enter value for " + parameters[i].Name);
                string input = Console.ReadLine();
                if (parameters[i].ParameterType == typeof(int))
                    constructorValues[i] = int.Parse(input);
                else
                    constructorValues[i] = input;
            }
            object obj = chosenConstructor.Invoke(constructorValues);
            Console.WriteLine("Object created successfully");
            while (true)
            {
                Console.WriteLine("1 Set Property");
                Console.WriteLine("2 View Properties");
                Console.WriteLine("3 Call Method");
                Console.WriteLine("4 Exit");
                string choice = Console.ReadLine();
                switch (choice)
                {
                    case "1":
                        PropertyInfo[] properties = type.GetProperties();
                        foreach (var prop in properties)
                            Console.WriteLine(prop.Name);
                        Console.WriteLine("Enter property name:");
                        string propName = Console.ReadLine();
                        PropertyInfo property = type.GetProperty(propName);
                        if (property == null)
                        {
                            Console.WriteLine("Property not found");
                            break;
                        }
                        Console.WriteLine("Enter new value:");
                        string value = Console.ReadLine();
                        try
                        {
                            if (property.PropertyType == typeof(int))
                                property.SetValue(obj, int.Parse(value));
                            else
                                property.SetValue(obj, value);
                            Console.WriteLine("Updated successfully");
                        }
                        catch
                        {
                            Console.WriteLine("Invalid value type");
                        }
                        break;
                    case "2":
                        PropertyInfo[] props = type.GetProperties();
                        foreach (var prop in props)
                        {
                            Console.WriteLine(prop.Name + " = " + prop.GetValue(obj));
                        }
                        break;
                    case "3":
                        MethodInfo[] methods = type.GetMethods();
                        foreach (var method in methods)
                        {
                            if (!method.IsSpecialName)
                                Console.WriteLine(method.Name);
                        }
                        Console.WriteLine("Enter method name:");
                        string methodName = Console.ReadLine();
                        MethodInfo methodInfo = type.GetMethod(methodName);
                        if (methodInfo == null)
                        {
                            Console.WriteLine("Method not found");
                            break;
                        }
                        ParameterInfo[] methodParams = methodInfo.GetParameters();
                        object[] methodValues = new object[methodParams.Length];
                        for (int i = 0; i < methodParams.Length; i++)
                        {
                            Console.WriteLine("Enter value for " + methodParams[i].Name);
                            string input = Console.ReadLine();
                            if (methodParams[i].ParameterType == typeof(int))
                                methodValues[i] = int.Parse(input);
                            else
                                methodValues[i] = input;
                        }
                        try
                        {
                            object result = methodInfo.Invoke(obj, methodValues);
                            if (result != null)
                                Console.WriteLine("Result: " + result);
                        }
                        catch
                        {
                            Console.WriteLine("Error invoking method");
                        }
                        break;
                    case "4":
                        return;
                    default:
                        Console.WriteLine("Invalid option");
                        break;
                }
            }
        }
    }
}