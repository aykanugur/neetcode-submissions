class Solution:
    def searchMatrix(self, matrix: List[List[int]], target: int) -> bool:
        flat_list = [num for row in matrix for num in row]
        left = 0
        right = len(flat_list) - 1
        
        while left <= right:
            middle = (left + right) // 2
            if flat_list[middle] == target:
                return True
            elif flat_list[middle] > target:
                right = middle - 1
            else:
                left = middle + 1
                
        return False