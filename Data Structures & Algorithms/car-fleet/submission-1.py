class Solution:
    def carFleet(self, target: int, position: List[int], speed: List[int]) -> int:
        filo_sayisi = 0
        yol = []
        for i in range(len(position)):
            yol.append({
                "pos": position[i],
                "speed": speed[i]
            })

        # pos değerine göre sıralama (hedefe en yakın olan en başta)
        yol.sort(key=lambda araba: araba["pos"], reverse=True)

        prev_time = 0.0
        for car in yol:
            time_needed = (target - car["pos"]) / car["speed"]
            if time_needed > prev_time:
                filo_sayisi += 1
                prev_time = time_needed

        return filo_sayisi