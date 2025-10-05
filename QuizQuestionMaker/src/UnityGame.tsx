import React from "react";
import { Unity, useUnityContext } from "react-unity-webgl";

const UnityGame: React.FC = () => {
  const { unityProvider, isLoaded, loadingProgression } = useUnityContext({
    loaderUrl: "/unity/Build/quiz.loader.js",
    dataUrl: "/unity/Build/quiz.data",
    frameworkUrl: "/unity/Build/quiz.framework.js",
    codeUrl: "/unity/Build/quiz.wasm",
  });

  return (
    <div style={{ width: "100%", textAlign: "center" }}>
      {!isLoaded && (
        <p>Loading... {Math.round(loadingProgression * 100)}%</p>
      )}
      <Unity
        unityProvider={unityProvider}
        style={{ width: "100%", height: "600px", background: "#000" }}
      />
    </div>
  );
};

export default UnityGame;
