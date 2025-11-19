from cmath import log10
from subsystem import Subsystem
import time
from grove.adc import ADC
from grove.grove_mini_pir_motion_sensor import GroveMiniPIRMotionSensor
from grove.grove_sound_sensor import GroveSoundSensor
import seeed_python_reterminal.core as rt
from gpiozero import Button, Servo
import json
import argparse

LINE_BREAK = "----------------------------------------"

class SecuritySubsystem(Subsystem):
    def __init__(self):
        self.adc = ADC()
        self.sound_sensor = GroveSoundSensor(2)
        self.motion_sensor = GroveMiniPIRMotionSensor(16)
        self.door_sensor = Button(5)
        self.lock = Servo(12)
        self.motion_message = False
        self.lock_state_message = False

    def read_noise_levels(self):
        noise = self.sound_sensor.sound
        #This is the conversion to dB but I will only implement at a later stage
        #dB = 20 * math.log10(noise)
        self.print_data("Noise", noise)
    
    def read_luminosity(self):
        self.print_data("Luminosity", rt.illuminance)

    def read_motion(self):
        self.motion_message = True
        print("Motion detected.")
        print(LINE_BREAK)

    def read_lock_state(self):
        if self.lock.value == 1.0:
            self.lock_state_message = True
            print("Locked")
        else:
            self.lock_state_message = False
            print("Unlocked")

        print(LINE_BREAK)

    def read_door_state(self):
        if self.door_sensor.is_pressed:
            print("Door closed")
        else:
            print("Door open")

        print(LINE_BREAK)

    def read_buzzer_state(self):
        if rt.buzzer:
            print("Buzzer on")
        else:
            print("Buzzer off")

        print(LINE_BREAK)

    def change_buzzer_state(self, state):
        rt.buzzer = state

    def change_lock_state(self, locked):
        if locked:
            self.lock.max()
        else:
            self.lock.min()

    def get_all_data(self):
            self.read_noise_levels()
            self.read_luminosity()
            self.motion_sensor.on_detect = self.read_motion
            self.read_lock_state()
            self.read_buzzer_state()
            self.read_door_state()

            return json.dumps({'noise': round(self.sound_sensor.sound, 2),
                    'luminosity': round(rt.illuminance, 2),
                    'motion': self.motion_message,
                    'lock': self.lock_state_message,
                    'buzzer': rt.buzzer,
                    'door': self.door_sensor.is_pressed
                })