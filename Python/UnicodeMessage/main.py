import operator
import requests
import sys

from bs4 import BeautifulSoup

class UnicodeCoordinates:
    def __init__(self, x_coordinate, unicode_character, y_coordinate):
        self.xCoordinate = int(x_coordinate)
        self.unicodeCharacter = unicode_character
        self.yCoordinate = int(y_coordinate)

def get_table_google_doc(url):
    html_response = requests.get(url=url)

    soup = BeautifulSoup(html_response.text, 'html.parser')

    table = soup.find('table')

    return table

def output_unicode_message(unicodeCoordinates):
    currentYCoordinate = -1

    for unicodeCoordinate in unicodeCoordinates:

        if unicodeCoordinate.yCoordinate != currentYCoordinate:
            currentYCoordinate = unicodeCoordinate.yCoordinate            
            currentXCoordinate = int(-1)
            print("")

        nextXCoordinate = currentXCoordinate + 1
        
        if int(unicodeCoordinate.xCoordinate) == nextXCoordinate:
            print(unicodeCoordinate.unicodeCharacter, end="")
        else:
            length = (int(unicodeCoordinate.xCoordinate) - currentXCoordinate - 1)
            for index in range(length):
                print(" ", end="")
            print(unicodeCoordinate.unicodeCharacter, end="")

        currentXCoordinate = int(unicodeCoordinate.xCoordinate)

def parse_table(table):
    unicodeCoordinates = []

    for row in table.find_all('tr')[1:]:    # Skip the header row
        columns = row.find_all(['th', 'td'])
        unicodeCoordinates.append(UnicodeCoordinates(columns[0].text, columns[1].text, columns[2].text))

    return unicodeCoordinates

def main(args):
    try:
        documentUrl = args[0]
    except:
        print("Url of Google Document required.")
        return

    # Get the table from the document
    table = get_table_google_doc(documentUrl)

    # Parse the table into a list of UnicodeCoordinates
    unicodeCoordinates = parse_table(table)

    # Sort the list by the Y coordinate and then the X coordinate
    unicodeCoordinates.sort(key=operator.attrgetter('yCoordinate', 'xCoordinate'))

    # Output
    output_unicode_message(unicodeCoordinates)

if __name__ == "__main__":
    main(sys.argv[1:])