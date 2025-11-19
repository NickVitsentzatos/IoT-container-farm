import os
import math
import serial
import pynmea2
from time import sleep
from subsystem import Subsystem
import seeed_python_reterminal.core as rt
import seeed_python_reterminal.acceleration as rt_accel
from azure.iot.device import IoTHubDeviceClient, Message
import json

serial = serial.Serial('/dev/ttyAMA0', 9600, timeout=1)
serial.reset_input_buffer()
serial.flush()

class GeoLocationSubsystem(Subsystem):

    DEFAULT_INTERVAL = 10

    def __init__(self, interval = DEFAULT_INTERVAL):
        self.accelerometer = rt.get_acceleration_device()
        self.interval = interval

    #GPS
    def print_gps_data(self, line):
        msg = pynmea2.parse(line)
        if msg.sentence_type == 'GGA':
            lat = pynmea2.dm_to_sd(msg.lat)
            lon = pynmea2.dm_to_sd(msg.lon)

            if msg.lat_dir == 'S':
                lat = lat * -1

            if msg.lon_dir == 'W':
                lon = lon * -1

            return {"latitude" : lat, "longitude": lon}

    def read_gps(self):
        try:
            line = serial.readline().decode('utf-8')

            while len(line) > 0:
                data = self.print_gps_data(line)
                if data is not None:
                    return data
                line = serial.readline().decode('utf-8')
        
        except UnicodeDecodeError:
            line = serial.readline()


    #Pitch and roll
    def read_angles(self):
        while True:
            for event in self.accelerometer.read_loop():
                accelEvent = rt_accel.AccelerationEvent(event)
                if accelEvent.name != None:
                    if "X" in str(accelEvent.name):
                        x = accelEvent.value
                    if "Y" in str(accelEvent.name):               
                        y = accelEvent.value
                    if "Z" in str(accelEvent.name):
                        z = accelEvent.value
                    if 'x' in locals() and 'y' in locals() and 'z' in locals():
                        pitchAndRoll = self.get_pitch_roll(x, y, z)
                        del x, y, z
                        return pitchAndRoll

    def get_pitch_roll(self, accelerationX, accelerationY, accelerationZ):
        #https://www.hobbytronics.co.uk/accelerometer-info
        YandZSquaredSum = accelerationY**2 + accelerationZ**2
        XandZSquaredSum = accelerationX**2 + accelerationZ**2

        #Check to prevent division by 0
        if YandZSquaredSum is 0 or XandZSquaredSum is 0:
            return

        pitch = math.atan(accelerationX/math.sqrt(YandZSquaredSum))
        roll = math.atan (accelerationY/math.sqrt(XandZSquaredSum))

        return {"pitch" : math.degrees(pitch), "roll": math.degrees(roll)}


    #Vibration
    def read_vibration(self):
        while True:
            for event in self.accelerometer.read_loop():
                accelEvent = rt_accel.AccelerationEvent(event)
                if accelEvent.name != None:
                    if "X" in str(accelEvent.name):
                        if 'x' in locals():
                            x2 = accelEvent.value
                        else:
                            x = accelEvent.value
                    if "Y" in str(accelEvent.name):
                        if 'y' in locals():
                            y2 = accelEvent.value
                        else:                    
                            y = accelEvent.value
                    if "Z" in str(accelEvent.name):
                        if 'z' in locals():
                            z2 = accelEvent.value
                        else:
                            z = accelEvent.value
                    if 'x2' in locals() and 'y2' in locals() and 'z2' in locals():
                        xVibration = x2 - x
                        yVibration = y2 - y
                        zVibration = z2 - z
                        vibrations = math.sqrt(xVibration**2 + yVibration**2 + zVibration**2)
                        del x, y, z, x2, y2, z2
                        return vibrations

    #Buzzer
    def change_buzzer_state(self, status):
        rt.buzzer = status

    def read_buzzer_state(self):
        return rt.buzzer

    def read_all_data(self):
        try:
            self.client.connect()

            try:
                self.client.on_twin_desired_properties_patch_received = self.twin_patch_handler
            except:
                self.client.shutdown()
                
            while True:
                currentBuzzerState = self.read_buzzer_state()
                locationData = self.read_gps()
                pitchAndRoll = self.read_angles()
                vibrations = self.read_vibration()

                if locationData is not None:
                    msg_txt_formatted = json.dumps({'pitch': pitchAndRoll["pitch"],
                                'roll': pitchAndRoll["roll"],
                                'buzzerstate': currentBuzzerState,
                                'latitude': locationData["latitude"],
                                'longitude': locationData["longitude"],
                                'vibration': vibrations
                                })
                    message = Message(msg_txt_formatted)
                    self.client.send_message(message)
                    print(message)

                print(f"interval is: {self.interval}")
                sleep(self.interval)

        except KeyboardInterrupt:
            print("")
            print("User exited")
        except Exception:
            print("Unexpected exception!")
            raise
        finally:
            self.client.shutdown()

    def get_all_data(self):
        locationData = None
        while locationData is None:
            currentBuzzerState = self.read_buzzer_state()
            locationData = self.read_gps()
            pitchAndRoll = self.read_angles()
            vibrations = self.read_vibration()


            if locationData is not None:
                return json.dumps({'pitch': pitchAndRoll["pitch"],
                                'roll': pitchAndRoll["roll"],
                                'buzzerstate': currentBuzzerState,
                                'latitude': locationData["latitude"],
                                'longitude': locationData["longitude"],
                                'vibration': vibrations
                                })