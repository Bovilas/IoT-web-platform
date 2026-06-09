import requests
import random
import time

url = "http://localhost:5229"

ACTIVE_STATIONS = [3]

last = {}

def random_measurement(station_id):
    prev = last.get(station_id, {
        "temperature": 20.0,
        "humidity": 55.0,
        "pressure": 1013.0,
        "brightness": 5000.0,
        "uv": 3.0,
        "windSpeed": 4.0,
        "windDirection": 180.0,
    })

    new = {
        "stationId": station_id,
        "temperature":    round(prev["temperature"]    + random.uniform(-0.5, 0.5), 2),
        "humidity":       round(prev["humidity"]       + random.uniform(-1,   1),   2),
        "pressure":       round(prev["pressure"]       + random.uniform(-0.5, 0.5), 2),
        "brightness":     round(prev["brightness"]     + random.uniform(-200, 200),  2),
        "uv":             round(prev["uv"]             + random.uniform(-0.2, 0.2),  2),
        "windSpeed":      round(prev["windSpeed"]      + random.uniform(-0.5, 0.5),  2),
        "windDirection":  round(prev["windDirection"]  + random.uniform(-5,   5),    2),
    }

    last[station_id] = new
    return new

while True:
    for sid in ACTIVE_STATIONS:
        r = requests.post(f"{url}/api/weather", json=random_measurement(sid))
        print(f"Station {sid}: {r.status_code}")
    time.sleep(10)