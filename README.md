# 강남스냅 Thank You Card Maker v0.2.1

Windows 10 / 11 x64용 오프라인 웨딩 감사카드 편집기입니다. 고객의 사진과 문구를 서버로 전송하지 않습니다. Windows 기본 .NET Framework 4.x와 GDI+를 사용합니다.

## v0.2.1 변경 사항

- 턱시도 신랑과 웨딩드레스 신부의 강남스냅 캐릭터 아이콘을 추가했습니다. 앱, 설치·제거 파일 및 바로가기에 적용됩니다. 카드 디자인과 기존 편집 기능은 변경하지 않았습니다.

## 설치 및 업데이트

[GitHub Releases에서 v0.2.1 받기](https://github.com/NEO-82/thanks-card/releases/tag/v0.2.1)

- 설치판은 GangnamSnap_ThankYouCardMaker_v0.2.1_Setup.exe입니다. 이전 앱을 종료하고 같은 Windows 사용자로 설치하면 시작 메뉴에 등록됩니다. 바탕화면 바로가기는 선택 사항입니다.
- 무설치판은 GangnamSnap_ThankYouCardMaker_v0.2.1_Portable.zip입니다. 폴더 전체를 압축 해제하고 ThanksCardMaker.exe를 실행하세요. fonts 폴더와 templates.xml이 필요합니다.
- 코드 서명이 없습니다. 다운로드 출처와 SHA256SUMS.txt를 확인하세요. PowerShell의 `Get-FileHash 파일경로`로 SHA-256을 비교할 수 있습니다.
- Windows 설정의 설치된 앱에서 제거합니다. 사용자 디자인 설정과 출력 이미지는 보존됩니다. 작업 파일은 설치 경로 밖에 보관하세요.

## 한 팀 작업하기

1. 디자인을 고른 뒤 JPG, JPEG 또는 PNG 한 장을 선택하거나 탐색기에서 끌어 놓습니다. 위치는 드래그하고 휠로 1~5배 확대합니다. 상단 확대 버튼은 화면에만 적용됩니다.
2. 신랑과 신부의 이름을 입력합니다. 날짜는 연도 네 자리와 월·일을 숫자로 입력하고 Tab으로 이동합니다. 유효한 날짜만 선택한 형식으로 표시합니다. 표시를 해제하면 해당 공간을 인접한 문구에 배정합니다.
3. 감사 문구를 편집합니다. 서명은 자동 생성됩니다. 긴 문구는 영역 안에서 자동 축소되므로 휴대폰 가독성을 위해 4~6줄을 권장합니다. 저장 전 얼굴, 이름, 날짜를 확인하세요.
4. 저장 위치를 선택합니다. 출력은 sRGB 1080×1920이며 JPG 품질은 90, PNG는 무손실입니다. 같은 이름은 확인 후 교체합니다. 원본과 저장 폴더를 분리하세요.
5. 새 카드 만들기는 고객 정보와 사진을 지우고 기본 감사말을 복원합니다. 디자인과 폴더는 유지합니다. 원본 사진은 저장하지 않으며 최대 1억 2천만 화소, 작업 사본 긴 변 최대 4800px를 지원합니다.

## 글자 설정

오른쪽에서 글자 설정을 열고 아래로 스크롤합니다. 제목, 이름, 날짜, 감사 인사말 중 하나를 선택합니다. 서체 목록은 이름 검색, 최근 사용, 즐겨찾기와 모양 미리보기를 지원합니다. 크기와 자간은 카드 픽셀 기준이고 줄 간격은 백분율입니다. 굵기는 해당 서체가 지원할 때만 활성화됩니다. 최종 크기는 주어진 영역에 맞춰 작아질 수 있습니다.

- 현재 디자인 설정 저장은 선택한 디자인에 개인 설정을 연결합니다. 원본 XML은 바뀌지 않습니다.
- 나만의 디자인으로 저장은 이름을 붙인 별도 사본을 만듭니다. 글자 설정 하단 목록에서 불러오고 이름을 바꾸거나 삭제할 수 있습니다.
- 이 항목 기본값 복원은 선택한 글자 항목을 초기화합니다. 기본 디자인 복원은 해당 템플릿의 사용자 기본 설정만 지웁니다. 이름이 있는 사본은 유지합니다.
- PC 폰트는 설치된 글꼴을 참조합니다. 상업적 사용 조건은 폰트별로 확인하세요. 다른 PC에 없는 서체는 고운바탕으로 대체하고 안내합니다. 영문 전용 서체의 한글에도 고운바탕을 사용합니다.

## 로컬 데이터와 호환성

%LOCALAPPDATA%\\ThanksCardMaker에 마지막 폴더(folder.txt)와 글자 설정, 날짜 형식, 즐겨찾기 및 디자인(styles.xml)을 저장합니다. 두 배포판이 같은 Windows 사용자 설정을 공유합니다. 다른 PC로 옮길 때 앱을 종료한 상태에서 styles.xml을 백업하세요. 문구와 사진은 설정에 포함되지 않습니다. 동기화 폴더를 선택하면 해당 서비스의 설정에 따라 업로드될 수 있습니다.

v0.1.0은 편집 이력 파일이 없습니다. 기존 JPG·PNG를 보존하며 편집 가능한 프로젝트로 불러오는 기능은 없습니다. 설치판은 기존 templates.xml을 최초 업데이트 시 templates.v0.1.backup으로 백업합니다. 과거에 직접 편집한 XML은 자동 병합하지 않습니다.

## 디자인과 라이선스

기존 10종을 유지합니다. 제품 로고 원본이 없어 카드 하단에는 GANGNAM SNAP 워드마크를 사용합니다. templates.xml의 photo는 x, y, 너비, 높이입니다. bands는 제목, 날짜, 본문, 서명의 상단 및 하단 좌표 4쌍입니다. faces는 제목과 한글 기본 서체입니다. 숨긴 날짜 영역은 가장 가까운 항목과 합쳐집니다. 기본 템플릿 순서가 사용자 설정의 기준입니다.

내장 서체는 [Google Fonts 공식 저장소](https://github.com/google/fonts/tree/main/ofl)에서 받은 원본 TTF입니다. SIL OFL 1.1에 따라 앱과 함께 배포합니다. 각 패밀리의 저작권 표시와 라이선스는 fonts 폴더의 해당 -OFL.txt에 들어 있습니다. 폰트 파일만 따로 판매할 수 없습니다.

- [Allura](https://github.com/google/fonts/tree/main/ofl/allura) · [라이선스](fonts/Allura-OFL.txt)
- [GowunBatang](https://github.com/google/fonts/tree/main/ofl/gowunbatang) · [라이선스](fonts/GowunBatang-OFL.txt)
- [GowunDodum](https://github.com/google/fonts/tree/main/ofl/gowundodum) · [라이선스](fonts/GowunDodum-OFL.txt)
- [GreatVibes](https://github.com/google/fonts/tree/main/ofl/greatvibes) · [라이선스](fonts/GreatVibes-OFL.txt)
- [Limelight](https://github.com/google/fonts/tree/main/ofl/limelight) · [라이선스](fonts/Limelight-OFL.txt)
- [Marcellus](https://github.com/google/fonts/tree/main/ofl/marcellus) · [라이선스](fonts/Marcellus-OFL.txt)
- [NanumGothic](https://github.com/google/fonts/tree/main/ofl/nanumgothic) · [라이선스](fonts/NanumGothic-OFL.txt)
- [NanumMyeongjo](https://github.com/google/fonts/tree/main/ofl/nanummyeongjo) · [라이선스](fonts/NanumMyeongjo-OFL.txt)
- [NanumPenScript](https://github.com/google/fonts/tree/main/ofl/nanumpenscript) · [라이선스](fonts/NanumPenScript-OFL.txt)
- [Prata](https://github.com/google/fonts/tree/main/ofl/prata) · [라이선스](fonts/Prata-OFL.txt)

## 빌드 및 검증

Windows x64, .NET Framework 4.8, NSIS 3 Unicode 기본 설치 경로와 PowerShell 7을 사용합니다. 저장소 루트에서 `./build.ps1`을 실행하세요. C# 컴파일 후 테스트, 설치 파일 생성, 무설치판 압축을 실행합니다. 검증용 이미지는 임시 폴더에 생성됩니다. 실제 고객 정보는 테스트와 저장소에 넣지 마세요.

[GitHub Actions](https://github.com/NEO-82/thanks-card/actions/workflows/windows.yml)는 기존 설치판의 SHA-256 검증, 업데이트, 실행·종료·제거, 무설치판 테스트를 진행합니다. 버전 태그 릴리스 작업은 검증된 패키지와 체크섬을 GitHub Releases에 등록합니다. 실기 검수 시 Windows 11 FHD와 4K에서 화면 배율별 한글 입력, 드래그, 글자 설정 스크롤, 파일 대화상자와 모바일 출력의 가독성을 확인하세요.
