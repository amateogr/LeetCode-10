def group_the_people(group_sizes)
  result = []
  buckets = {}

  group_sizes.each_with_index do |size, id|
    bucket = (buckets[size] ||= [])
    bucket << id
    if bucket.length == size
      result << bucket
      buckets.delete(size)
    end
  end

  result
end
