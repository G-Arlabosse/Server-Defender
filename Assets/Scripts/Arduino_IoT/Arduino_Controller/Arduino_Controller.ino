#include <LiquidCrystal.h>
// The flag signals to the rest of the program an interrupt occured
static bool button_flag = false;

static int wave_enemy_count = 1;
static bool can_start_wave = true;
static int enemies_left = 0;

static int buttonPin = 2;
static int potPin = A2;
static int enemyCountPin = 10;
static int max_led_intensity = 150;

static int joycon_x = A1;
static int joycon_y = A0;
static float joycon_margin = 0.01;
const int rs = 12, en = 11, d4 = 6, d5 = 5, d6 = 4, d7 = 3;
LiquidCrystal lcd(rs, en, d4, d5, d6, d7);

// Interrupt handler, sets the flag for later processing
void buttonPress() {
  button_flag = true;
}

void setup() {
  
  pinMode(LED_BUILTIN, OUTPUT);
  // Internal pullup, no external resistor necessary
  pinMode(buttonPin,INPUT_PULLUP);
  pinMode(enemyCountPin, OUTPUT);
  analogWrite(enemyCountPin, 0);

  pinMode(joycon_x, INPUT);
  pinMode(joycon_y, INPUT);

  pinMode(potPin, INPUT);
  // 115200 is a common baudrate : fast without being overwhelming
  Serial.begin(115200);

  // As the button is in pullup, detect a connection to ground
  attachInterrupt(digitalPinToInterrupt(buttonPin),buttonPress,FALLING);

  // Wait for a serial connection
  while (!Serial.availableForWrite());
  // Make sure the buffer is clean !
  Serial.flush();
  // In case the Unity project isn't synced with the boolean.
  Serial.println("river 1");

  // set up the LCD's number of columns and rows:
  lcd.begin(16, 2);
}

void loop() {


  //Processes joystick
  delay(10);
  int vrx = analogRead(joycon_x);
  int vry = analogRead(joycon_y);
  float x_value = vrx /1024.0 - 0.5;
  float y_value = vry /1024.0 - 0.5;
  if (abs(x_value) > joycon_margin || abs(y_value) > joycon_margin) {
    Serial.print("Move ");
    Serial.print(String(x_value)+" ");
    Serial.println(String(y_value));
  }


  if (can_start_wave) {
    // Slows reaction down a bit but prevents _most_ button press misdetections.
    delay(200);

    int potentiometre = analogRead(potPin);
    wave_enemy_count = 1 + (potentiometre * 49) / 1023;

    lcd.clear();
    lcd.setCursor(0,0);
    lcd.print("Next wave:");
    lcd.setCursor(0, 1);
    lcd.print((String)wave_enemy_count + " enemies");
    
    if (button_flag) {

      short potentiometre = analogRead(potPin);
      wave_enemy_count = 1 + (potentiometre * 49) / 1023;
      enemies_left = wave_enemy_count;

      // Use print to add another part before the new line ; note the space !
      Serial.print("StartLevel ");
      // Complete the message with the value and a new line.
      Serial.println(wave_enemy_count);
      analogWrite(enemyCountPin, max_led_intensity);

      // Clear the interrupt flag so we don't re-do the change.
      button_flag = false;
      can_start_wave = false;
    }
  }
  else{
    lcd.clear();
    lcd.setCursor(0, 0);
    lcd.print("Enemies left: " + (String)enemies_left);
  }
}

// Handles incoming messages
// Called by Arduino if any serial data has been received
void serialEvent()
{
  String message = Serial.readStringUntil('\n');
  String command = getValue(message, ' ', 0);
  if (command == "ENEMIES_LEFT") {
    enemies_left = getValue(message, ' ', 1).toInt();
    int intensity = max_led_intensity * ((float)enemies_left / wave_enemy_count);
    analogWrite(10,intensity);
  } 
  
  else if (message == "WAVE_OVER") {
    can_start_wave = true;
  }
}

String getValue(String data, char separator, int index)
{
    int found = 0;
    int strIndex[] = { 0, -1 };
    int maxIndex = data.length() - 1;

    for (int i = 0; i <= maxIndex && found <= index; i++) {
        if (data.charAt(i) == separator || i == maxIndex) {
            found++;
            strIndex[0] = strIndex[1] + 1;
            strIndex[1] = (i == maxIndex) ? i+1 : i;
        }
    }
    return found > index ? data.substring(strIndex[0], strIndex[1]) : "";
}
