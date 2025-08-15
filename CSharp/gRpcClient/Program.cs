using System;
using GrpcData;
using Grpc.Core;
using Google.Protobuf.WellKnownTypes;
using System.Threading.Tasks;

namespace ExampleGrpcClient
{
	class MainClass
	{
		public static async Task Main(string[] args)
		{
			var channel = new Channel("localhost", 12345, ChannelCredentials.Insecure);
			var client = new DataTable.DataTableClient(channel);

			string? input = Console.ReadLine();

			if (input == null) input = "R";
			input = input.ToUpper();

			if( input == "R")
			{
				var reply = client.GetData(new Empty());
				while (await reply.ResponseStream.MoveNext())
				{
					Console.WriteLine(reply.ResponseStream.Current.Data);
				}

				Console.ReadKey();
			}
			else if (input == "A")
			{
				for( int i = 0; i < 5; i++)
				{
					client.SetData(new Request
					{
						Type = OperationType.Add,
						No = -1,
						Data = new StationTbl
						{
							No = i,
							Name = $"Test Station {DateTime.Now.ToString("HH:mm:ss")}:{i}",
							Presense = false,
							Instruct = false
						}
					});
				}				
			}
			else if (input == "R")
			{
				for (int i = 0; i < 3; i++)
				{
					client.SetData(new Request
					{
						Type = OperationType.Remove,
						No = 0
					});
				}
			}
			else if (input == "U")
			{
				client.SetData(new Request
				{
					Type = OperationType.Update,
					No = 0,
					Data = new StationTbl
					{
						No = 0,
						Name = $"Update Station {DateTime.Now.ToString("HH:mm:ss")}",
						Presense = true,
						Instruct = true
					}
				});
			}
		}
	}
}