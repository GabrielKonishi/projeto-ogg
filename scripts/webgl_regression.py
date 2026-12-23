if not __debug__:
    raise RuntimeError("WebGL regression requires active assertions")

from http.server import SimpleHTTPRequestHandler, ThreadingHTTPServer
from io import BytesIO
from pathlib import Path
from threading import Thread
import os
import numpy as np
from PIL import Image
from playwright.sync_api import sync_playwright

os.chdir(os.environ["OGG_WEB"])
out = Path(os.environ["OGG_CAPTURES"])
class Quiet(SimpleHTTPRequestHandler):
    def log_message(self, *args): pass
    def do_GET(self):
        if self.path == "/favicon.ico":
            self.send_response(204); self.end_headers(); return
        super().do_GET()
server = ThreadingHTTPServer(("127.0.0.1", 0), Quiet)
Thread(target=server.serve_forever, daemon=True).start()
with sync_playwright() as p:
    browser = p.chromium.launch(executable_path=os.environ.get("OGG_CHROMIUM", "/usr/bin/chromium"),args=["--use-angle=swiftshader","--enable-unsafe-swiftshader"])
    for w,h in [(960,540),(640,480)]:
        if os.getenv("WIDTH") and w!=int(os.environ["WIDTH"]): continue
        page = browser.new_page(viewport={"width":w,"height":h})
        events, errors = [], []
        def log(m):
            if m.text.startswith("OGG "): events.append(m.text.strip())
            if m.type == "error" or "Exception:" in m.text: errors.append(m.text[:300])
        page.on("console",log)
        page.on("pageerror",lambda e:errors.append(str(e)))
        route = "4" if w==960 else "5"
        flag = "FRANK_CONTRA_CHANTAGEADO" if route=="4" else "FRANK_MORTO"
        def ready():
            page.locator("#status").wait_for(state="detached",timeout=90000)
            canvas=page.locator("canvas")
            assert canvas.bounding_box()=={"x":0,"y":0,"width":w,"height":h}
            canvas.click()
            page.wait_for_timeout(3000)
        def press(k='e',ms=180):
            page.keyboard.down(k)
            page.wait_for_timeout(ms)
            page.keyboard.up(k)
            page.wait_for_timeout(190)
        def shot(name):
            data=page.locator("canvas").screenshot()
            (out/f"{w}-{name}.png").write_bytes(data)
            return np.asarray(Image.open(BytesIO(data)).convert("RGB")).astype(int)
        def same(a,b,tol=.3):
            diff=np.mean(abs(a-b))
            assert diff < tol,(diff,events,errors)
        def m1():
            return [e for e in events if e.startswith("OGG M1:")]
        def check(event,n):
            assert m1() and m1()[-1]==f"OGG M1: {event}; remaining={n}",(event,n,events,errors)
        def lines(n):
            for i in range(n): press()
        def reload():
            page.wait_for_timeout(1200)
            page.reload()
            ready()
        ppm=min(w/16,h/10)
        half=int(.39*ppm)
        level=slice(int(h/2+.22*ppm),int(h/2+2.60*ppm),3)
        center=round(w/2+5.5*ppm)
        def walk(x,goal,name):
            for tries in range(5):
                if abs(x-goal)<=.4: return
                press("d" if goal>x else "a",max(120,int(275*abs(goal-x))))
                crop=shot(name)[level]
                diffs=np.array([min(np.abs(crop[:,k-half:k+half]-t).mean() for t in templates)
                    for k in range(half,w-half,2)])
                x=(half+2*diffs.argmin()-w/2)/ppm
                print(w,name,x,round(diffs.min(),1),flush=True)
            assert abs(x-goal)<.8,(x,goal,events)
        page.goto(f"http://127.0.0.1:{server.server_port}")
        ready()
        shot("opening")
        lines(5)
        check("opening complete",8)
        shot("deadline")
        press("d",4000)
        shot("exit")
        press()
        assert "OGG location: Street" in events,(events,errors)
        shot("street")
        thought = "OGG thought: *I need something strong. I'm not sleeping tonight, even if I try.*"
        assert events.count(thought)==1,events
        lines(2)
        assert events.count(thought)==1 and events[-1]=="OGG location: Street",events
        press("a",2900)
        for _ in range(12):
            press("a",355)
            press()
            if "OGG location: Bar" in events: break
        assert "OGG location: Bar" in events,(events,errors)
        menu=shot("bar")
        template=menu[level,center-half:center+half]
        templates=[template,template[:,::-1]]
        print(w,"PASS opening, street, bar",events,flush=True)
        if route=="4":
            press("1")
            check("overheard FREE",8)
            lines(2)
        def blocked(name):
            before=shot(name)
            press("2")
            same(before,shot(name+"-blocked"))
        blocked("no-clues")
        walk(5.5,3.1,"slip")
        press()
        check("loan lead FREE",8)
        shot("slip-text")
        lines(2)
        blocked("one-clue")
        press("a",2900)
        shot("watch")
        press()
        check("watch lead FREE",8)
        lines(2)
        before=shot("both")
        press("2")
        shot("confirm-investigation")
        press("Escape")
        same(before,shot("cancelled"))
        check("watch lead FREE",8)
        press("2")
        press("e",550)
        check("investigated 1 block",7)
        lines(5)
        after=shot("investigated")
        press("2")
        lines(5)
        same(after,shot("review"))
        check("investigated 1 block",7)
        print(w,"PASS two spatial leads, investigation gate, Esc and review",flush=True)
        if route=="4":
            press("4")
            press("Escape")
            same(after,shot("contra-cancelled"))
            press("4")
        else:
            press()
            check("means FREE",7)
            press()
            press("Escape")
            check("approach abandoned FREE",7)
            press()
            check("means FREE",7)
            press()
            walk(-2.6,0,"opportunity")
            press()
            check("opportunity FREE",7)
            press()
            walk(0,3.1,"conceal")
            press()
            press("Escape")
            check("opportunity FREE",7)
            press()
        shot("commit")
        press("e",600)
        check(flag,6)
        shot("route")
        lines(3)
        shot("decided")
        print(w,"PASS route",flag,flush=True)
        reload()
        shot("restored")
        press("6")
        length=2 if route=="4" else 3
        shot("consequence")
        lines(length)
        check("slice complete FREE",6)
        end=shot("end")
        for k in "12345":press(k)
        same(end,shot("locked"))
        press("6")
        lines(length)
        same(end,shot("repeat"))
        assert sum("slice complete FREE; remaining=6" in e for e in events)==2,events
        press()
        assert events[-1]=="OGG location: Street",events
        outside=shot("bar-outside")
        reload()
        same(outside,shot("bar-outside-reloaded"))
        press()
        assert events[-1]=="OGG location: Bar",events
        same(end,shot("return"))
        assert not errors,errors
        print(w,"PASS reload, consequence, end, repeat FREE, no errors",events,flush=True)
        page.close()
