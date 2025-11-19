from geo_location_subsystem import GeoLocationSubsystem
from plant_subsystem import PlantSubsystem
from security_subsystem import SecuritySubsystem

import os
from time import sleep
from dotenv import load_dotenv
from azure.iot.device import IoTHubDeviceClient, Message
from datetime import datetime

RECEIVED_MESSAGES = 0
LINE_BREAK = "----------------------------------------"

class AllSubsystems():
    DEFAULT_TELEMETRY_INTERVAL = 10

    def __init__(self, telemetry_interval = DEFAULT_TELEMETRY_INTERVAL):
        self.telemetry_interval = telemetry_interval

        self.geoLocationSubsystem = GeoLocationSubsystem()
        self.plantSubsystem = PlantSubsystem()
        self.securitySubsystem = SecuritySubsystem()

        load_dotenv()
        self.create_client()

    def create_client(self):
        CONNECTION_STRING = os.getenv("IOTHUB_DEVICE_CONNECTION_STRING")

        self.client = IoTHubDeviceClient.create_from_connection_string(CONNECTION_STRING)

        try:
            self.client.on_twin_desired_properties_patch_received = self.twin_patch_handler
        except:
            self.client.shutdown()

    def send_telemetry(self):
        geoLocationDummyData = '{"pitch": 499, "roll": 49, "buzzerstate": false, "latitude": 50, "longitude": 40, "vibration": 60}'
        plantDummyData = '{"temperature": -50.0, "humidity": 50, "moisture": 40, "water_level": 50, "fan_status": false, "light_status": true}'
        securityDummyData = '{"noise": 499, "luminosity": 49, "motion": false, "lock": false, "buzzer": false, "door": false}'
        MSG_TEXT = '[{geoLocation}, {plant}, {security}]'

        while True:
            geoLocationData = self.geoLocationSubsystem.get_all_data()
            plantData = self.plantSubsystem.get_all_data()
            securityData = self.securitySubsystem.get_all_data()

            # Dummy data
            #geoLocationData = geoLocationDummyData
            #plantData = plantDummyData
            #securityData = securityDummyData

            msg_text = MSG_TEXT.format(geoLocation=geoLocationData, plant=plantData, security=securityData)
            message = Message(msg_text)
            self.client.send_message(message)
            print(message)
            sleep(self.telemetry_interval)

    # Define behavior for receiving twin desired property patches
    def twin_patch_handler(self, twin_patch):
        current_time = datetime.now().strftime("%H:%M:%S")
        print("\n[{}] Twin patch received\n".format(current_time))
        
        for key, value in twin_patch.items():
            if not key.startswith('$'):
                self.client.patch_twin_reported_properties({ key: value })

            if key.lower() == 'telemetryinterval':
                self.telemetry_interval = value
                current_time = datetime.now().strftime("%H:%M:%S")
                print("[{0}] Updated interval to {1}".format(current_time, value))

            # Begin checking for device states
            if key == "lights":
                self.plantSubsystem.change_light_state(value)
            elif key == "fan":
                self.plantSubsystem.change_fan_state(value)
            elif key == "lock":
                self.securitySubsystem.change_lock_state(value)
            elif key == "securityBuzzer":
                self.securitySubsystem.change_buzzer_state(value)
            elif key == "geoBuzzer":
                self.geoLocationSubsystem.change_buzzer_state(value)

        current_time = datetime.now().strftime("%H:%M:%S")    
        print("[{0}] Twin Patch: {1}\n".format(current_time, twin_patch))

def main():
    allSubsystems = AllSubsystems()
    allSubsystems.send_telemetry()

if __name__ == "__main__":
    main()
