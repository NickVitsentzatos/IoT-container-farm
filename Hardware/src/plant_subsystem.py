from subsystem import Subsystem

from grove.grove_temperature_humidity_aht20 import GroveTemperatureHumidityAHT20
from grove.adc import ADC
from grove.gpio import GPIO
import chainable_rgb_direct
import json

UNKNOWN_VALUE = 'Unknown'
LINE_BREAK = "----------------------------------------"

class PlantSubsystem(Subsystem):
    def __init__(self):
        self.temperature_sensor = GroveTemperatureHumidityAHT20(0x38, 4)
        self.fan = GPIO(18, GPIO.OUT)
        self.moisture_sensor = ADC()
        self.water_level_sensor = ADC()
        self.led = chainable_rgb_direct.rgb_led()

        self.temperature = UNKNOWN_VALUE
        self.humidity = UNKNOWN_VALUE
        self.fan_status = UNKNOWN_VALUE
        self.moisture = UNKNOWN_VALUE
        self.water_level = UNKNOWN_VALUE
        self.light_status = UNKNOWN_VALUE

    def get_temperature_humidity(self):
        temperature, humidity = self.temperature_sensor.read()
        return (float(str(round(temperature, 2))), float(str(round(humidity, 2))))

    def handle_temperature_humidity(self):
        temperature, humidity = self.get_temperature_humidity()
        self.temperature = temperature
        self.humidity = humidity
        self.print_data("Temperature", temperature, 'C')
        self.print_data("Humidity", humidity, '%')

    def handle_read_fan(self):
        print(self.fan.read())
        self.fan_status = True if self.fan.read() == 1 else False
        self.print_data("Fan", self.fan_status)

    def change_fan_state(self, state):
        status = "on" if state else "off"
        print("Turning fan {0} ...".format(status))
        self.fan.write(1 if state else 0)

    def handle_moisture(self):
        self.moisture = self.moisture_sensor.read_voltage(0)
        self.print_data("Moisture", self.moisture, 'M')
        
    def handle_water_level(self):
        self.water_level = self.water_level_sensor.read_voltage(4)
        self.print_data("Water Level", self.water_level, "U")

    def handle_read_light(self):
        self.light_status = True

        if (self.led.r_all[0] == 0 and self.led.g_all[0] == 0 and self.led.b_all[0] == 0):
            self.light_status = False

        self.print_data("Light", self.light_status)

    def change_light_state(self, state):
        status = "on" if state else "off"
        print("Turning light {0} ...".format(status))
        if state:
            self.led.setColorRGBs([255, 255], [255, 255], [255, 255], 2)
        else:
            self.led.setColorRGBs([0, 0], [0, 0], [0, 0], 2)

    def get_all_data(self):
        self.handle_temperature_humidity()
        self.handle_read_fan()
        self.handle_moisture()
        self.handle_water_level()
        self.handle_read_light()

        return json.dumps({
            'temperature': self.temperature,
            'humidity': self.humidity,
            'moisture': self.moisture,
            'waterLevel': self.water_level,
            'fan': self.fan_status,
            'lights': self.light_status
        })