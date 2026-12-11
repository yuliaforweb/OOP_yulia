#!/usr/bin/env python3
"""Навчальний сервер: статичні файли build/web + JSON API афіші.
Запуск: python3 tools/server.py 8080 build/web
?mode=: ok | hang (20 с) | timeout (6 с) | error (500) | empty | regfail (409 на реєстрації)"""
import json, sys, time
from datetime import datetime, timedelta, timezone
from functools import partial
from http.server import SimpleHTTPRequestHandler, ThreadingHTTPServer
from urllib.parse import urlparse, parse_qs

def events():
    now = datetime.now(timezone.utc)
    mk = lambda i, t, p, m, s: {"id": i, "title": t, "place": p, "seats": s,
                                "startsAt": (now + timedelta(minutes=m)).isoformat()}
    return [mk(1, "День відкритих дверей", "Актова зала", 95, 120),
            mk(2, "Хакатон «Мобільний застосунок»", "Лабораторія 214", 340, 30),
            mk(3, "Лекція про Flutter", "Аудиторія 305", 1500, 60)]

class H(SimpleHTTPRequestHandler):
    def _send(self, code, obj):
        body = json.dumps(obj, ensure_ascii=False).encode()
        self.send_response(code); self.send_header("Content-Type", "application/json; charset=utf-8")
        self.send_header("Content-Length", str(len(body))); self.end_headers(); self.wfile.write(body)
    def _api(self, post):
        u = urlparse(self.path); mode = parse_qs(u.query).get("mode", ["ok"])[0]
        if mode == "hang": time.sleep(20)
        if mode == "timeout": time.sleep(6)
        if mode == "error": return self._send(500, {"error": "Внутрішня помилка сервера"})
        if post and mode == "regfail": return self._send(409, {"error": "місць немає"})
        if post: return self._send(200, {"ok": True})
        if u.path == "/api/events": return self._send(200, [] if mode == "empty" else events())
        if u.path == "/api/stats": return self._send(200, {"total": 3, "seatsLeft": 210})
        self._send(404, {"error": "не знайдено"})
    def do_GET(self):
        if self.path.startswith("/api/"): return self._api(False)
        super().do_GET()
    def do_POST(self): self._api(True)
    def log_message(self, f, *a): print("%s %s" % (self.command, self.path), flush=True)

port, root = int(sys.argv[1]), sys.argv[2]
ThreadingHTTPServer(("127.0.0.1", port), partial(H, directory=root)).serve_forever()
