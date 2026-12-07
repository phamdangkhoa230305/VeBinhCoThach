"""Project-local MCP HTTP client fallback. Never writes global configuration."""
import argparse,json,urllib.request
from pathlib import Path
ROOT=Path(__file__).resolve().parents[1]
STATE=ROOT/'.cache/unity-mcp-client-session.json'
URL='http://127.0.0.1:8080/mcp'

def send(payload,session=None):
    headers={'Content-Type':'application/json','Accept':'application/json, text/event-stream','MCP-Protocol-Version':'2024-11-05'}
    if session:headers['Mcp-Session-Id']=session
    request=urllib.request.Request(URL,json.dumps(payload).encode(),headers,method='POST')
    with urllib.request.urlopen(request,timeout=180) as response:
        raw=response.read().decode();new_session=response.headers.get('Mcp-Session-Id')
    if not raw:return {},new_session
    if raw.lstrip().startswith('{'):return json.loads(raw),new_session
    messages=[json.loads(line[6:]) for line in raw.splitlines() if line.startswith('data: ')]
    for message in messages:
        if message.get('id')==payload.get('id') and ('result' in message or 'error' in message):
            return message,new_session
    if 'id' not in payload:return {},new_session
    raise RuntimeError('MCP stream did not contain the requested response id')

def main():
    parser=argparse.ArgumentParser();parser.add_argument('method');parser.add_argument('--params',default='{}');parser.add_argument('--params-file',type=Path)
    args=parser.parse_args()
    session=json.loads(STATE.read_text()).get('session') if STATE.exists() else None
    if not session:
        response,session=send({'jsonrpc':'2.0','id':1,'method':'initialize','params':{'protocolVersion':'2024-11-05','capabilities':{},'clientInfo':{'name':'VeBinhCoThach-project-tools','version':'1'}}})
        if 'error' in response:raise RuntimeError(response['error'])
        send({'jsonrpc':'2.0','method':'notifications/initialized'},session)
        STATE.parent.mkdir(parents=True,exist_ok=True);STATE.write_text(json.dumps({'session':session}))
    params=json.loads(args.params_file.read_text(encoding='utf-8-sig') if args.params_file else args.params)
    result,_=send({'jsonrpc':'2.0','id':2,'method':args.method,'params':params},session)
    print(json.dumps(result,ensure_ascii=True))

if __name__=='__main__':main()
