using System;
using System.Threading.Tasks;
using Google.Protobuf.WellKnownTypes;
using Grpc.Core;
using GrpcData;

namespace GrpcServer
{
	class Program
	{
		public static void Main(string[] args)
		{
			var server = new Server
			{
				Services = { DataTable.BindService(new DataTableService()) },
				Ports = { new ServerPort("localhost", 12345, ServerCredentials.Insecure) }
			};
			server.Start();

			Console.WriteLine("gRPC Server Start! <Press anykey to shutdown the server>");
			Console.ReadKey();

			server.ShutdownAsync().Wait();
		}
	}

	internal class DataTableService : DataTable.DataTableBase
	{
		private List<StationTbl> list = new List<StationTbl>();
		private int updateCount = 0;
		private int count = 0;

		public override async Task GetData(Empty request, IServerStreamWriter<Datas> responseStream, ServerCallContext context)
		{
			// 1回目は必ず返す
			await responseStream.WriteAsync(new Datas
			{
				Data = { list }
			});

			count++;
			Console.WriteLine($"GateData :{count}");

			DateTime sendTime = DateTime.Now;
			int oldCount = updateCount;

			while (true)
			{
				TimeSpan spn = DateTime.Now - sendTime;
				
				// 変化あり・60秒ごと
				if (oldCount != updateCount || spn > TimeSpan.FromSeconds(60))
				{
					oldCount = updateCount;

					await responseStream.WriteAsync(new Datas
					{
						Data = { list }
					});

					sendTime = DateTime.Now;
				}
				await Task.Delay(TimeSpan.FromMicroseconds(1));
			}
		}

		public override Task<Result> SetData(Request request, ServerCallContext context)
		{
			bool result = false;

			count++;
			Console.WriteLine($"SetData :{count}");

			switch (request.Type)
			{
				case OperationType.Add:

					if( request.No < 0 || list.Count < request.No )
					{
						list.Add(request.Data);
						result = true;
					}
					else if(list.Count > request.No)
					{
						list.Insert(request.No, request.Data);
						result = true;
					}
					break;

				case OperationType.Remove:
					if (request.No >= 0 && list.Count > request.No)
					{
						list.RemoveAt(request.No);
						result = true;
					}
					break;

				case OperationType.Update:
					if (request.No >= 0 && list.Count > request.No)
					{
						list[request.No] = request.Data;
						result = true;
					}
					break;
			}

			if (result)	updateCount++;

			return Task.FromResult(new Result
			{
				Success = result,
				No = list.Count
			});
		}
	}
}