metadata name = 'Replace Abbreviation Function'
metadata description = 'Replaces the abbreviation placeholder in a passed string.'

@export()
func replaceAbbreviation(original string, abbreviation string) string => 
  replace(original, '{abbreviation}', abbreviation)
