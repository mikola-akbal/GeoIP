using System;
using System.Collections.Generic;

namespace GeoIP.Classes
{
	public class PortionViewModel
	{
		// Количество записей в порции
		public UInt32 RecordsPerPortion { get; set; }
		// Общее количество записей
		public UInt32 RecordsCount { get; set; }
		// Сколько записей пропустить
		public UInt32 Skip { get; set; }

		// Навигация между порциями - устанавливаецца в представлениях
		public navigation Navigation { get; set; }

		/* Флаг ошибки при формировании порции
		 * Используецца только В ЧАСТИ кода, поскольку некоторые функции не предполагают ошибок
		*/
		public bool Error { get; set; }
		// Сообщение об ошибке
		public string ErrorMessage { get; set; }

		public PortionViewModel()
		{
			RecordsPerPortion = 20;

			// Создаём для удобства - чтобы не создавать каждый раз в использующем коде
			Navigation = new navigation();

			// Для удобства - чтобы не приходилось присваивать множество раз в использующем коде
			ErrorMessage = "";
		}

		/* Навигация между порциями с помощью AJAX
		 * Предусматривает включение в Unobtrusive AJAX форму поля Skip
		*/
		public class navigation
		{
			// Метод - "get" или "post"
			public string Method { get; set; }
			// Url
			public string Url { get; set; }
			// CSS-селектор элемента, который должен обновить Ajax-запрос
			public string Update { get; set; }
			// Список дополнительных (скрытых) полей в форму AJAX
			public List<Input> Inputs { get; set; }

			public navigation()
			{
				Method = "get";

				/* Для удобства сразу создадим пустой список -
				 * чтобы не нужно было создавать её в использующем коде
				*/
				Inputs = new List<Input>();
			}

			// Дополнительное скрытое поле в форме AJAX
			public class Input
			{
				public string Type { get; set; }
				public string Name { get; set; }
				public string Value { get; set; }

				public Input(string type, string name, string value)
				{
					Type = type;
					Name = name;
					Value = value;
				}
			}
		}

		/* Нормализует Skip
		 * Если Skip >= RecordsCount, выборка будет пустой.
		 * В этом случае Skip устанавливаецца в значение,
		 * указывающее на последнюю порцию.
		 *
		 * В контроллере должна вызывацца после установки значений
		 * Skip и RecordsCount, но перед формированием выборки
		 * с использованием пары Skip(), Take().
		*/
		public void NormalizeSkip()
		{
			if (Skip >= RecordsCount)
			{
				Int32 NormalizedSkip = (Int32)RecordsCount - (Int32)RecordsPerPortion;

				if (NormalizedSkip < 0)
				{
					NormalizedSkip = 0;
				}

				Skip = (UInt32)NormalizedSkip;
			}
		}

		// Есть ли в списке порция для меньшего Skip-а
		public bool HasLessSkip()
		{
			if (Skip > 0)
			{
				return true;
			}

			return false;
		}

		// Есть ли в списке порция для бОльшего Skip-а
		public bool HasGreaterSkip()
		{
			if (Skip + RecordsPerPortion < RecordsCount)
			{
				return true;
			}

			return false;
		}

		// Меньший Skip для соседней порции
		public UInt32 LessSkip()
		{
			// Минус число записей в порции
			Int32 Result = (Int32)Skip - (Int32)RecordsPerPortion;

			// Если вылазит за пределы общего количества записей - Skip для последних записей
			if (Result >= RecordsCount)
			{
				Result = (Int32)RecordsCount - (Int32)RecordsPerPortion;
			}

			if (Result < 0)
			{
				Result = 0;
			}

			return (UInt32)Result;
		}

		// бОльший Skip для соседней порции
		public UInt32 GreaterSkip()
		{
			return Skip + RecordsPerPortion;
		}

		// Наибольший Skip для последней порции
		public UInt32 GreatestSkip()
		{
			Int32 GreatestSkip = (Int32)RecordsCount - (Int32)RecordsPerPortion;

			if (GreatestSkip < 0)
			{
				GreatestSkip = 0;
			}

			return (UInt32)GreatestSkip;
		}

		// Наименьший Skip - для самой первой порции
		public UInt32 LowestSkip()
		{
			return 0;
		}
	}
}
