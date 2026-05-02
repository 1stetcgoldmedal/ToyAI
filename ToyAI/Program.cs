// 1. AI의 뇌 (가중치 행렬 역할을 하는 단일 변수)
// AI는 처음엔 아무것도 모르므로 임의의 쓰레기 값(예: 0.1)으로 시작합니다.
// 목표: 이 숫자가 학습을 통해 스스로 '3.0'에 도달해야 합니다.
double weight = 0.1;

// 2. 학습률 (Learning Rate)
// 미분 기울기를 구한 뒤, 한 번에 얼마나 숫자를 고칠지 결정하는 보폭입니다.
double learningRate = 0.01;

Console.WriteLine("=== AI 학습 시작 (목표: 입력값의 3배를 맞추는 가중치 찾기) ===\n");

// 3. 에포크(Epoch): 훈련 반복 횟수 (`for`문)
for (int epoch = 1; epoch <= 100; epoch++)
{
    // [훈련 데이터]
    double input = 5.0;        // 입력: 5
    double targetOutput = 15.0; // 정답: 15 (입력의 3배)

    // 단계 1: 예측 (Forward Pass) - 현재 뇌 상태로 정답을 찍어봄
    double prediction = input * weight;

    // 단계 2: 오차 계산 (Loss) - 얼마나 틀렸는가?
    double error = prediction - targetOutput;

    // 단계 3: 미분을 통한 학습 (Backpropagation & Gradient Descent)
    // 오차 함수(MSE)를 가중치에 대해 '편미분'한 결과 공식은 놀랍게도 아주 단순합니다: (오차 * 입력값)
    double gradient = error * input;

    // 핵심: 미분된 기울기(gradient)의 반대 방향으로 가중치를 업데이트!
    weight = weight - (learningRate * gradient);

    // 10번마다 AI의 뇌 상태 출력
    if (epoch % 10 == 0)
    {
        Console.WriteLine($"[Epoch {epoch,3}] 예측값: {prediction,7:F4} | 오차: {error,8:F4} | 현재 가중치(뇌): {weight,6:F4}");
    }
}

Console.WriteLine("\n=== 학습 완료! 실전 테스트 ===");
double testInput = 10.0;
double finalPrediction = testInput * weight;
Console.WriteLine($"입력값 {testInput} 을(를) 주었을 때 AI의 대답: {finalPrediction:F4} (정답: 30)");
Console.WriteLine($"-> AI의 가중치가 '3.0'에 완벽히 수렴했습니다.");