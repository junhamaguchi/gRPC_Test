import grpc
import data_pb2
import data_pb2_grpc
from google.protobuf import empty_pb2

def run():
    try:
        print("=== gRPCクライアントを開始します ===")
        print("localhost:12345に接続を試行中...")
        
        with grpc.insecure_channel('localhost:12345') as channel:
            print("チャンネルが作成されました")
            stub = data_pb2_grpc.DataTableStub(channel)
            print("スタブが作成されました")
            
            # GetData()には空のリクエストオブジェクトを渡す必要があります
            print("GetData()を呼び出し中...")
            response_stream = stub.GetData(empty_pb2.Empty())
            print("GetData()が呼び出されました")
            
            print("=== 駅データを受信中 ===")
            count = 0
            # ストリームレスポンスを処理
            for response in response_stream:
                count += 1
                print(f"\n--- データセット {count} ---")
                for i, station in enumerate(response.Data):
                    print(f"  STATION {i+1}: No.{station.no} - {station.name}")
                    print(f"    PRESENSE: {station.presense}, INSTRUCT: {station.instruct}")
            
            print(f"\n=== 合計 {count} 件のデータセットを受信しました ===")
            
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
