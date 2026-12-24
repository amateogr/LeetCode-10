def find_array(pref)
  (pref.length - 1).downto(1) { |i| pref[i] ^= pref[i - 1] }
  pref
end
