using System;
using System.Collections.Generic;

namespace AgendaPro
{
	class Persona
	{
		public int Id { get; set; }
		public string Nombre { get; set; }
		public string Telefono { get; set; }

		public Persona(int id, string nombre, string telefono)
		{
			Id = id;
			Nombre = nombre;
			Telefono = telefono;
		}
	}

	class Cita
	{
		public int PersonaId { get; set; }
		public DateTime Fecha { get; set; }
		public string Descripcion { get; set; }

		public Cita(int personaId, DateTime fecha, string descripcion)
		{
			PersonaId = personaId;
			Fecha = fecha;
			Descripcion = descripcion;
		}
	}

	class Program
	{
		static List<Persona> personas = new List<Persona>();
		static List<Cita> citas = new List<Cita>();

		static void Main(string[] args)
		{
			int opcion = 0;
			do
			{
				Console.WriteLine("\n=== Sistema AgendaPro ===");
				Console.WriteLine("1. Registrar persona");
				Console.WriteLine("2. Listar personas");
				Console.WriteLine("3. Crear cita");
				Console.WriteLine("4. Listar citas por Persona");
				Console.WriteLine("5. Mostrar todas las citas");
				Console.WriteLine("6. Salir");
				Console.Write("Seleccione una opción: ");

				try
				{
					opcion = int.Parse(Console.ReadLine());
				}
				catch
				{
					Console.WriteLine("Error: debe ingresar un número válido.");
					continue;
				}

				switch (opcion)
				{
					case 1:
						RegistrarPersona();
						break;
					case 2:
						ListarPersonas();
						break;
					case 3:
						CrearCita();
						break;
					case 4:
						ListarCitasPorPersona();
						break;
					case 5:
						MostrarTodasLasCitas();
						break;
					case 6:
						Console.WriteLine("Saliendo del sistema...");
						break;
					default:
						Console.WriteLine("Opción no válida.");
						break;
				}

			} while (opcion != 6);
		}

		static void RegistrarPersona()
		{
			try
			{
				Console.Write("Ingrese ID: ");
				int id = int.Parse(Console.ReadLine());

				if (personas.Exists(p => p.Id == id))
				{
					Console.WriteLine("El ID ya existe. Intente con otro.");
					return;
				}

				Console.Write("Ingrese nombre: ");
				string nombre = Console.ReadLine();

				Console.Write("Ingrese teléfono: ");
				string telefono = Console.ReadLine();

				personas.Add(new Persona(id, nombre, telefono));
				Console.WriteLine("Persona registrada con éxito.");
			}
			catch
			{
				Console.WriteLine("Error: datos inválidos.");
			}
		}

		static void ListarPersonas()
		{
			Console.WriteLine("\n=== Lista de Personas ===");
			foreach (var p in personas)
			{
				Console.WriteLine($"ID: {p.Id} | Nombre: {p.Nombre} | Teléfono: {p.Telefono}");
			}
			if (personas.Count == 0)
				Console.WriteLine("No hay personas registradas.");
		}

		static void CrearCita()
		{
			try
			{
				Console.Write("Ingrese el ID de la persona: ");
				int personaId = int.Parse(Console.ReadLine());

				if (!personas.Exists(p => p.Id == personaId))
				{
					Console.WriteLine("No existe una persona con ese ID.");
					return;
				}

				Console.Write("Ingrese fecha de la cita (dd/mm/yyyy): ");
				DateTime fecha = DateTime.Parse(Console.ReadLine());

				Console.Write("Ingrese descripción: ");
				string descripcion = Console.ReadLine();

				citas.Add(new Cita(personaId, fecha, descripcion));
				Console.WriteLine("Cita registrada correctamente.");
			}
			catch
			{
				Console.WriteLine("Error: formato de datos inválido.");
			}
		}

		static void ListarCitasPorPersona()
		{
			try
			{
				Console.Write("Ingrese el ID de la persona: ");
				int personaId = int.Parse(Console.ReadLine());

				var citasPersona = citas.FindAll(c => c.PersonaId == personaId);

				if (citasPersona.Count == 0)
				{
					Console.WriteLine("No hay citas para este ID.");
					return;
				}

				Console.WriteLine($"\n=== Citas de Persona {personaId} ===");
				foreach (var c in citasPersona)
				{
					Console.WriteLine($"{c.Fecha.ToShortDateString()} | {c.Descripcion}");
				}
			}
			catch
			{
				Console.WriteLine("Error al ingresar el ID.");
			}
		}

		static void MostrarTodasLasCitas()
		{
			Console.WriteLine("\n=== Todas las Citas ===");
			foreach (var c in citas)
			{
				Console.WriteLine($"{c.PersonaId} | {c.Fecha.ToShortDateString()} | {c.Descripcion}");
			}
			if (citas.Count == 0)
				Console.WriteLine("No hay citas registradas.");
		}
	}
}

