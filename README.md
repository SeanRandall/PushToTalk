# PushToTalk for Windows

A tiny, dependency-free Windows tray application that keeps the default
microphone muted except while a chosen key is held down.

Run PushToTalk.exe. It lives in the notification area (system tray), immediately
mutes the selected default microphone, and unmutes it only while the configured
key is physically held down.

Configuration
-------------
Edit PushToTalk.ini beside the executable, then right-click the tray icon and
choose "Reload configuration".

Key accepts F1 through F24, A-Z, 0-9, CAPSLOCK, SPACE, TAB, ENTER, ESC, PAUSE,
SCROLLLOCK, INSERT, DELETE, HOME, END, PAGEUP, PAGEDOWN, LCTRL, RCTRL, LSHIFT,
RSHIFT, LALT, RALT, or a Windows virtual-key number such as 0x7C.

The default is F13. Many keyboards do not have an F13 key, but keyboard/mouse
software can map an unused button to it without interfering with normal typing.

DeviceRole=Communications controls Windows' default communications microphone.
Use DeviceRole=Console to control the normal default recording device instead.

MuteOnExit=true leaves the microphone muted when the app exits.

Sounds
------
Place down.wav and up.wav beside PushToTalk.exe (or in the app's current working
directory). down.wav plays when the microphone becomes live; up.wav plays when
it is muted again. Either file may be omitted for no sound on that event.

Complete Windows virtual-key code list
--------------------------------------
Set Key to the hexadecimal value in the first column. Codes marked reserved,
undefined, or unassigned are included for completeness but should not be used.

0x01  VK_LBUTTON              Left mouse button
0x02  VK_RBUTTON              Right mouse button
0x03  VK_CANCEL               Control-Break
0x04  VK_MBUTTON              Middle mouse button
0x05  VK_XBUTTON1             X1 mouse button
0x06  VK_XBUTTON2             X2 mouse button
0x07                           Reserved
0x08  VK_BACK                 Backspace
0x09  VK_TAB                  Tab
0x0A-0x0B                     Reserved
0x0C  VK_CLEAR                Clear
0x0D  VK_RETURN               Enter
0x0E-0x0F                     Unassigned
0x10  VK_SHIFT                Shift
0x11  VK_CONTROL              Ctrl
0x12  VK_MENU                 Alt
0x13  VK_PAUSE                Pause
0x14  VK_CAPITAL              Caps Lock
0x15  VK_KANA/VK_HANGUL       IME Kana/Hangul
0x16  VK_IME_ON               IME On
0x17  VK_JUNJA                IME Junja
0x18  VK_FINAL                IME Final
0x19  VK_HANJA/VK_KANJI       IME Hanja/Kanji
0x1A  VK_IME_OFF              IME Off
0x1B  VK_ESCAPE               Escape
0x1C  VK_CONVERT              IME Convert
0x1D  VK_NONCONVERT           IME Nonconvert
0x1E  VK_ACCEPT               IME Accept
0x1F  VK_MODECHANGE           IME Mode Change
0x20  VK_SPACE                Spacebar
0x21  VK_PRIOR                Page Up
0x22  VK_NEXT                 Page Down
0x23  VK_END                  End
0x24  VK_HOME                 Home
0x25  VK_LEFT                 Left Arrow
0x26  VK_UP                   Up Arrow
0x27  VK_RIGHT                Right Arrow
0x28  VK_DOWN                 Down Arrow
0x29  VK_SELECT               Select
0x2A  VK_PRINT                Print
0x2B  VK_EXECUTE              Execute
0x2C  VK_SNAPSHOT             Print Screen
0x2D  VK_INSERT               Insert
0x2E  VK_DELETE               Delete
0x2F  VK_HELP                 Help
0x30-0x39  0-9                Number-row keys
0x3A-0x40                     Undefined
0x41-0x5A  A-Z                Letter keys
0x5B  VK_LWIN                 Left Windows key
0x5C  VK_RWIN                 Right Windows key
0x5D  VK_APPS                 Applications key
0x5E                           Reserved
0x5F  VK_SLEEP                Computer Sleep
0x60-0x69  VK_NUMPAD0-9       Numeric keypad 0-9
0x6A  VK_MULTIPLY             Keypad Multiply
0x6B  VK_ADD                  Keypad Add
0x6C  VK_SEPARATOR            Separator
0x6D  VK_SUBTRACT             Keypad Subtract
0x6E  VK_DECIMAL              Keypad Decimal
0x6F  VK_DIVIDE               Keypad Divide
0x70-0x87  VK_F1-VK_F24       Function keys F1-F24
0x88-0x8F                     Reserved
0x90  VK_NUMLOCK              Num Lock
0x91  VK_SCROLL               Scroll Lock
0x92-0x96                     OEM-specific
0x97-0x9F                     Unassigned
0xA0  VK_LSHIFT               Left Shift
0xA1  VK_RSHIFT               Right Shift
0xA2  VK_LCONTROL             Left Ctrl
0xA3  VK_RCONTROL             Right Ctrl
0xA4  VK_LMENU                Left Alt
0xA5  VK_RMENU                Right Alt
0xA6  VK_BROWSER_BACK         Browser Back
0xA7  VK_BROWSER_FORWARD      Browser Forward
0xA8  VK_BROWSER_REFRESH      Browser Refresh
0xA9  VK_BROWSER_STOP         Browser Stop
0xAA  VK_BROWSER_SEARCH       Browser Search
0xAB  VK_BROWSER_FAVORITES    Browser Favorites
0xAC  VK_BROWSER_HOME         Browser Home
0xAD  VK_VOLUME_MUTE          Volume Mute
0xAE  VK_VOLUME_DOWN          Volume Down
0xAF  VK_VOLUME_UP            Volume Up
0xB0  VK_MEDIA_NEXT_TRACK     Next Track
0xB1  VK_MEDIA_PREV_TRACK     Previous Track
0xB2  VK_MEDIA_STOP           Stop Media
0xB3  VK_MEDIA_PLAY_PAUSE     Play/Pause Media
0xB4  VK_LAUNCH_MAIL          Launch Mail
0xB5  VK_LAUNCH_MEDIA_SELECT  Select Media
0xB6  VK_LAUNCH_APP1          Launch Application 1
0xB7  VK_LAUNCH_APP2          Launch Application 2
0xB8-0xB9                     Reserved
0xBA  VK_OEM_1                Layout-specific punctuation
0xBB  VK_OEM_PLUS             Plus
0xBC  VK_OEM_COMMA            Comma
0xBD  VK_OEM_MINUS            Minus
0xBE  VK_OEM_PERIOD           Period
0xBF  VK_OEM_2                Layout-specific punctuation
0xC0  VK_OEM_3                Layout-specific punctuation
0xC1-0xC2                     Reserved
0xC3  VK_GAMEPAD_A            Gamepad A
0xC4  VK_GAMEPAD_B            Gamepad B
0xC5  VK_GAMEPAD_X            Gamepad X
0xC6  VK_GAMEPAD_Y            Gamepad Y
0xC7  VK_GAMEPAD_RIGHT_SHOULDER  Right shoulder
0xC8  VK_GAMEPAD_LEFT_SHOULDER   Left shoulder
0xC9  VK_GAMEPAD_LEFT_TRIGGER    Left trigger
0xCA  VK_GAMEPAD_RIGHT_TRIGGER   Right trigger
0xCB  VK_GAMEPAD_DPAD_UP         D-pad Up
0xCC  VK_GAMEPAD_DPAD_DOWN       D-pad Down
0xCD  VK_GAMEPAD_DPAD_LEFT       D-pad Left
0xCE  VK_GAMEPAD_DPAD_RIGHT      D-pad Right
0xCF  VK_GAMEPAD_MENU             Menu
0xD0  VK_GAMEPAD_VIEW             View
0xD1  VK_GAMEPAD_LEFT_THUMBSTICK_BUTTON   Left stick button
0xD2  VK_GAMEPAD_RIGHT_THUMBSTICK_BUTTON  Right stick button
0xD3  VK_GAMEPAD_LEFT_THUMBSTICK_UP       Left stick Up
0xD4  VK_GAMEPAD_LEFT_THUMBSTICK_DOWN     Left stick Down
0xD5  VK_GAMEPAD_LEFT_THUMBSTICK_RIGHT    Left stick Right
0xD6  VK_GAMEPAD_LEFT_THUMBSTICK_LEFT     Left stick Left
0xD7  VK_GAMEPAD_RIGHT_THUMBSTICK_UP      Right stick Up
0xD8  VK_GAMEPAD_RIGHT_THUMBSTICK_DOWN    Right stick Down
0xD9  VK_GAMEPAD_RIGHT_THUMBSTICK_RIGHT   Right stick Right
0xDA  VK_GAMEPAD_RIGHT_THUMBSTICK_LEFT    Right stick Left
0xDB  VK_OEM_4                Layout-specific punctuation
0xDC  VK_OEM_5                Layout-specific punctuation
0xDD  VK_OEM_6                Layout-specific punctuation
0xDE  VK_OEM_7                Layout-specific punctuation
0xDF  VK_OEM_8                Layout-specific punctuation
0xE0                           Reserved
0xE1  VK_OEM_AX               OEM AX
0xE2  VK_OEM_102              OEM 102-key key
0xE3  VK_ICO_HELP             ICO Help
0xE4  VK_ICO_00               ICO 00
0xE5  VK_PROCESSKEY           IME Process
0xE6  VK_ICO_CLEAR            ICO Clear
0xE7  VK_PACKET               Unicode packet input
0xE8                           Unassigned
0xE9  VK_OEM_RESET            OEM Reset
0xEA  VK_OEM_JUMP             OEM Jump
0xEB  VK_OEM_PA1              OEM PA1
0xEC  VK_OEM_PA2              OEM PA2
0xED  VK_OEM_PA3              OEM PA3
0xEE  VK_OEM_WSCTRL           OEM WSCTRL
0xEF  VK_OEM_CUSEL            OEM CUSEL
0xF0  VK_OEM_ATTN             OEM ATTN
0xF1  VK_OEM_FINISH           OEM Finish
0xF2  VK_OEM_COPY             OEM Copy
0xF3  VK_OEM_AUTO             OEM Auto
0xF4  VK_OEM_ENLW             OEM ENLW
0xF5  VK_OEM_BACKTAB          OEM Backtab
0xF6  VK_ATTN                 Attn
0xF7  VK_CRSEL                CrSel
0xF8  VK_EXSEL                ExSel
0xF9  VK_EREOF                Erase EOF
0xFA  VK_PLAY                 Play
0xFB  VK_ZOOM                 Zoom
0xFC  VK_NONAME               Reserved name
0xFD  VK_PA1                  PA1
0xFE  VK_OEM_CLEAR            OEM Clear

Official reference: https://learn.microsoft.com/windows/win32/inputdev/virtual-key-codes

Startup
-------
To run it when you sign in, press Win+R, enter shell:startup, and place a shortcut
to PushToTalk.exe in that folder.

Notes
-----
The app changes the Windows endpoint mute state, so it applies broadly to apps
using that microphone. Apps with their own mute state can still mute themselves.
