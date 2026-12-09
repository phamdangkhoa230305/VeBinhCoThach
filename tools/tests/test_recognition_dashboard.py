"""The native dashboard no longer binds or publishes campaign progress."""
import importlib.util
from pathlib import Path

spec=importlib.util.spec_from_file_location('recognition_dashboard',Path(__file__).parents[1]/'setup_adafruit_dashboard.py')
dashboard=importlib.util.module_from_spec(spec)
spec.loader.exec_module(dashboard)


def test_dashboard_has_confidence_threshold_and_no_campaign_controls():
    blocks=dashboard.block_specs()
    feeds={connection['feed_id'] for block in blocks for connection in block['block_feeds']}
    assert feeds=={'vbc-confidence','vbc-confidence-threshold','vbc-recognition-display'}
    assert not any('Tiến trình' in block['name'] or block['visual_type']=='selector' for block in blocks)


def test_install_removes_only_retired_campaign_block_without_deleting_feed_data():
    class Response:
        status_code=200
        def __init__(self,value):self.value=value
        def json(self):return self.value
    class Cloud:
        username='test'
        def __init__(self):
            self.blocks=[{'id':9,'name':'Tiến trình chiến dịch','block_feeds':[{'feed':{'key':'vbc-campaign-display'}}]},
                         {'id':10,'name':'Other widget','visual_type':'text','block_feeds':[],'size_y':1}]
            self.deleted=[]
        def _ensure_feed(self,key,create):
            assert key in dashboard.DISPLAY_FEEDS
        def _request(self,method,path,**kwargs):
            if path.endswith('/feeds'):
                return Response([{'key':key} for key in dashboard.DISPLAY_FEEDS])
            if '/feeds/' in path:
                assert method=='PUT'
                return Response({})
            if path.endswith('/blocks') and method=='GET':return Response(self.blocks)
            if '/blocks/' in path and method=='DELETE':
                self.deleted.append(path)
                self.blocks=[b for b in self.blocks if b['id']!=int(path.rsplit('/',1)[-1])]
                return Response({})
            if path.endswith('/blocks') and method=='POST':
                block={**kwargs['json']['block'],'id':100+len(self.blocks)}
                block['block_feeds']=[{'feed':{'key':x['feed_id']}} for x in block['block_feeds']]
                self.blocks.append(block)
                return Response(block)
            return Response({'key':dashboard.KEY,'visibility':'private'})
    cloud=Cloud()
    result=dashboard.install(cloud)
    assert result['campaignProgressRemoved'] is True
    assert cloud.deleted==['test/dashboards/ve-binh-co-thach/blocks/9']
    assert any(b['id']==10 for b in cloud.blocks)
    assert result['noOriginalFeedsOrDataDeleted'] is True
