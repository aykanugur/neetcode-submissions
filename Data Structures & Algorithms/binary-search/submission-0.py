class Solution:
    def search(self, nums: List[int], target: int) -> int:
        left = 0
        right = len(nums) - 1

        while left <= right:
            p = left + (right - left) // 2
            if nums[p] == target:
                return p
            elif nums[p] > target:
                right = p - 1
            else:
                left = p + 1

        return -1