"""Local drawing utility; saves real user strokes, never generated samples."""
import argparse,json,re,tkinter as tk
from tkinter import ttk,messagebox
from pathlib import Path
from datetime import datetime,timezone
from uuid import uuid4
from PIL import Image,ImageDraw

ROOT=Path(__file__).resolve().parents[2]
LABELS=['meteor','wind','barrier','invalid']
def main():
    parser=argparse.ArgumentParser(description='Draw actual gestures into grouped sessions.');parser.add_argument('--writer',required=True);parser.add_argument('--session',required=True);args=parser.parse_args()
    for value in [args.writer,args.session]:
        if not re.fullmatch(r'[a-zA-Z0-9_-]{1,40}',value):parser.error('Writer/session: use 1–40 ASCII letters, numbers, underscore or dash.')
    window=tk.Tk();window.title('Vệ Binh — thu dữ liệu ký hiệu');window.resizable(False,False)
    label=tk.StringVar(value='meteor');status=tk.StringVar();strokes=[];current=[]
    image=Image.new('RGB',(384,384),'white');draw=ImageDraw.Draw(image)
    ttk.Label(window,text=f'Writer: {args.writer}  |  Session: {args.session}').pack(pady=8)
    ttk.Label(window,text='meteor: tam giác  •  wind: xoắn ốc  •  barrier: vòng tròn  •  invalid: nét sai').pack(padx=12,pady=4)
    ttk.Combobox(window,textvariable=label,values=LABELS,state='readonly').pack(pady=6)
    canvas=tk.Canvas(window,width=384,height=384,bg='white',cursor='cross');canvas.pack(padx=12,pady=8)
    def clear():
        nonlocal image,draw,current
        canvas.delete('all');image=Image.new('RGB',(384,384),'white');draw=ImageDraw.Draw(image);strokes.clear();current=[]
    def start(event):
        nonlocal current
        current=[(max(0,min(383,event.x)),max(0,min(383,event.y)))];strokes.append(current)
    def move(event):
        if not current:return
        point=(max(0,min(383,event.x)),max(0,min(383,event.y)))
        canvas.create_line(*current[-1],*point,width=7,fill='black',capstyle='round');draw.line([current[-1],point],fill='black',width=7);current.append(point)
    def save():
        if not any(len(stroke)>1 for stroke in strokes):messagebox.showinfo('Chưa có nét','Hãy vẽ một mẫu trước khi lưu.');return
        folder=ROOT/'ml/data/raw'/args.writer/args.session/label.get();folder.mkdir(parents=True,exist_ok=True)
        name=datetime.now(timezone.utc).strftime('%Y%m%dT%H%M%S')+'_'+uuid4().hex[:8]
        image.save(folder/(name+'.png'))
        (folder/(name+'.json')).write_text(json.dumps({'writer':args.writer,'session':args.session,'label':label.get(),'strokes':strokes,'canvasSize':[384,384]},ensure_ascii=False),encoding='utf-8')
        status.set(f'Đã lưu {label.get()} — {len(list(folder.glob("*.png")))} mẫu trong phiên');clear()
    canvas.bind('<ButtonPress-1>',start);canvas.bind('<B1-Motion>',move)
    controls=ttk.Frame(window);controls.pack(pady=8)
    ttk.Button(controls,text='Xóa nét',command=clear).pack(side='left',padx=8);ttk.Button(controls,text='Lưu và vẽ tiếp',command=save).pack(side='left',padx=8)
    ttk.Label(window,textvariable=status).pack(pady=10);window.mainloop()
if __name__=='__main__':main()
