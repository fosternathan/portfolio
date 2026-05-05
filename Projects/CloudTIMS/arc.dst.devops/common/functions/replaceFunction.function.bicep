metadata name = 'Replace Function Function'
metadata description = 'Replaces the function placeholder in a passed string.'

@export()
func replaceFunction(original string, function string) string => 
  replace(original, '{function}', function)
