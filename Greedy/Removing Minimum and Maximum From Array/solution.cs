class Solution:
    def minimumDeletions(self, nums: List[int]) -> int:
        if len(nums) == 1:
            return 1

        min_number = 1000000
        min_number_index = 0
        max_number = -1000000
        max_number_index = 0

        for i in range(len(nums)):
            if nums[i] < min_number:
                min_number = nums[i]
                min_number_index = i
            if nums[i] > max_number:
                max_number = nums[i]
                max_number_index = i

        if min_number_index < max_number_index:
            both_side_deletion = (min_number_index + 1) + (len(nums) - max_number_index)
        else:
            both_side_deletion = (max_number_index + 1) + (len(nums) - min_number_index)

        # Delete only from the front
        starting_deletion = max(min_number_index, max_number_index) + 1

        # Delete only from the back
        if min_number_index < max_number_index:
            ending_deletion = len(nums) - min_number_index
        else:
            ending_deletion = len(nums) - max_number_index

        if len(nums) == 2:
            return both_side_deletion

        elif both_side_deletion <= starting_deletion and both_side_deletion <= ending_deletion:
            return both_side_deletion

        elif starting_deletion <= both_side_deletion and starting_deletion <= ending_deletion:
            return starting_deletion

        elif ending_deletion <= both_side_deletion and ending_deletion <= starting_deletion:
            return ending_deletion

        return -1
