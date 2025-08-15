import grpc
import data_pb2
import data_pb2_grpc
from google.protobuf import empty_pb2

def run():
    try:
        with grpc.insecure_channel('localhost:12345') as channel:
            stub = data_pb2_grpc.DataTableStub(channel)
            
            # StationTblオブジェクトを作成
            station_data = data_pb2.StationTbl(
                no=100,
                name="Test Station",
                presense=True,
                instruct=False
            )
            
            # Requestオブジェクトを作成（すべての必要なフィールドを含む）
            request = data_pb2.Request(
                type=data_pb2.OperationType.ADD,
                no=100,
                Data=station_data
            )
            
            response = stub.SetData(request)
            print(response)

    except grpc.RpcError as e:
        print(f"gRPCエラーが発生しました: {e.code()}")
        print(f"エラーメッセージ: {e.details()}")
    except ConnectionRefusedError:
        print("接続が拒否されました。サーバーが起動しているか確認してください。")
    except Exception as e:
        print(f"予期しないエラーが発生しました: {e}")
        print(f"エラーの種類: {type(e).__name__}")
        import traceback
        traceback.print_exc()

if __name__ == '__main__':
    run()
