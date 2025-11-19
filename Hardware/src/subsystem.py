import os
from dotenv import load_dotenv
from azure.iot.device import IoTHubDeviceClient, Message
from datetime import datetime

DEFAULT_ENV_NAME = '../.env' # In /Hardware

class Subsystem:
    '''
    This class represents all subsystems. Logic that is duplicated amongst all other child classes
    (subsystems) will be merged into here. For example, the telemtry and .env loading.
    '''
    def __init__(self, connection_string: str, device_id: str, interval: int, env_name: str = DEFAULT_ENV_NAME):
        load_dotenv(env_name)
        
        self.interval = interval
        self.connection_string = self.load_environment_variable(connection_string)
        self.device_id = self.load_environment_variable(device_id)
        self.client = IoTHubDeviceClient.create_from_connection_string(self.connection_string)

    def load_environment_variable(self, env_var):
        if not os.environ.get(env_var):
                raise KeyError("Missing environment variable '{0}'. Please see the .env.example file for an example.".format(env_var))
            
        return os.environ.get(env_var)

    def print_data(self, name, value, suffix = None):
        if suffix == None:
            print("%-30s %4.7s" % (name, value))
            return

        print("%-30s %4.7s" % (name, "{0} {1}".format(value, suffix)))

    def send_telemetry_message(self, payload):
        message = Message(payload)
        current_time = datetime.now().strftime("%H:%M:%S")

        print("\n[{0}] Sending message: {1}".format(current_time, message))
        self.client.send_message(message)

    def twin_patch_handler(self, twin_patch):
        current_time = datetime.now().strftime("%H:%M:%S")
        print("\n[{}] Twin patch received\n".format(current_time))
        
        for key, value in twin_patch.items():
            if not key.startswith('$'):
                self.client.patch_twin_reported_properties({ key: value })

            if key.lower() == 'interval':
                self.interval = value
                current_time = datetime.now().strftime("%H:%M:%S")
                print("[{0}] Updated interval to {1}".format(current_time, value))

        current_time = datetime.now().strftime("%H:%M:%S")    
        print("[{0}] Twin Patch: {1}\n".format(current_time, twin_patch))