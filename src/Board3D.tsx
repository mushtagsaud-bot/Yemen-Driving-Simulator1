import { useEffect, useRef, useState } from "react";
import * as THREE from "three";
import { OrbitControls } from "three/examples/jsm/controls/OrbitControls.js";

type Props = {
  exploded: boolean;
  resetKey: number;
  onSelect: (id: string) => void;
};

type PartGroup = THREE.Group & { partId?: string; home?: THREE.Vector3 };

const COLORS = {
  pcb: 0x176b4b,
  pcbEdge: 0x0c3d30,
  gold: 0xd7a84b,
  silver: 0xaeb9c2,
  dark: 0x18232d,
  black: 0x101820,
  white: 0xe5eee8,
  blue: 0x315b86,
  red: 0xf05b55
};

function material(color: number, roughness = 0.48, metalness = 0) {
  return new THREE.MeshStandardMaterial({ color, roughness, metalness });
}

function box(
  parent: THREE.Group,
  size: [number, number, number],
  position: [number, number, number],
  color: number,
  roughness = 0.48,
  metalness = 0
) {
  const mesh = new THREE.Mesh(
    new THREE.BoxGeometry(...size),
    material(color, roughness, metalness)
  );
  mesh.position.set(...position);
  mesh.castShadow = true;
  mesh.receiveShadow = true;
  parent.add(mesh);
  return mesh;
}

function cylinder(
  parent: THREE.Group,
  radius: number,
  height: number,
  position: [number, number, number],
  color: number,
  radialSegments = 16
) {
  const mesh = new THREE.Mesh(
    new THREE.CylinderGeometry(radius, radius, height, radialSegments),
    material(color, 0.3, 0.72)
  );
  mesh.position.set(...position);
  mesh.castShadow = true;
  parent.add(mesh);
  return mesh;
}

function addPart(
  scene: THREE.Scene,
  id: string,
  position: [number, number, number],
  explodedOffset: [number, number, number] = [0, 0.34, 0]
) {
  const group = new THREE.Group() as PartGroup;
  group.partId = id;
  group.position.set(...position);
  group.home = new THREE.Vector3(...position);
  group.userData.explodedOffset = new THREE.Vector3(...explodedOffset);
  scene.add(group);
  return group;
}

function makeBoard(scene: THREE.Scene) {
  const board = new THREE.Group();
  board.name = "PCB";
  const width = 2.794;
  const length = 4.826;
  const base = new THREE.Mesh(
    new THREE.BoxGeometry(width, 0.105, length),
    new THREE.MeshStandardMaterial({
      color: COLORS.pcb,
      roughness: 0.68,
      metalness: 0.04
    })
  );
  base.position.y = 0;
  base.castShadow = true;
  base.receiveShadow = true;
  board.add(base);

  // Thin copper-coloured board edge, represented as a separate visual layer.
  const edge = new THREE.Mesh(
    new THREE.BoxGeometry(width + 0.012, 0.018, length + 0.012),
    material(COLORS.gold, 0.42, 0.45)
  );
  edge.position.y = -0.055;
  board.add(edge);

  // Mounting holes: dark centres and thin metallic rings.
  for (const x of [-1.18, 1.18]) {
    for (const z of [-2.19, 2.19]) {
      const ring = new THREE.Mesh(
        new THREE.CylinderGeometry(0.105, 0.105, 0.012, 28),
        material(COLORS.gold, 0.35, 0.6)
      );
      ring.position.set(x, 0.061, z);
      board.add(ring);
      const hole = new THREE.Mesh(
        new THREE.CylinderGeometry(0.066, 0.066, 0.014, 28),
        material(0x091510, 0.9, 0)
      );
      hole.position.set(x, 0.068, z);
      board.add(hole);
    }
  }

  // Illustrative copper traces on the solder mask; not manufacturing Gerber data.
  const traceMaterial = new THREE.MeshStandardMaterial({
    color: 0xb98243,
    roughness: 0.48,
    metalness: 0.42,
    transparent: true,
    opacity: 0.78
  });
  const traces: Array<[number, number, number, number]> = [
    [-0.92, -1.72, -0.35, -1.72], [-0.35, -1.72, -0.35, -1.22],
    [0.93, -1.62, 0.42, -1.62], [0.42, -1.62, 0.42, -1.05],
    [-0.9, 1.68, -0.48, 1.68], [-0.48, 1.68, -0.48, 1.18],
    [0.88, 1.74, 0.52, 1.74], [0.52, 1.74, 0.52, 1.15],
    [-0.9, 0.75, -0.64, 0.75], [-0.64, 0.75, -0.64, 0.2],
    [0.88, 0.86, 0.68, 0.86], [0.68, 0.86, 0.68, 0.32]
  ];
  for (const [x1, z1, x2, z2] of traces) {
    const dx = x2 - x1;
    const dz = z2 - z1;
    const line = new THREE.Mesh(
      new THREE.BoxGeometry(Math.max(Math.abs(dx), 0.025), 0.009, Math.max(Math.abs(dz), 0.025)),
      traceMaterial
    );
    line.position.set((x1 + x2) / 2, 0.059, (z1 + z2) / 2);
    board.add(line);
  }

  scene.add(board);
}

function makeHeader(scene: THREE.Scene, id: string, x: number) {
  const header = addPart(scene, id, [x, 0.12, 0], [x * 0.35, 0.42, 0]);
  const count = 19;
  for (let i = 0; i < count; i++) {
    const z = -2.17 + i * 0.241;
    box(header, [0.19, 0.09, 0.19], [0, 0.02, z], COLORS.black, 0.75);
    cylinder(header, 0.037, 0.43, [0, 0.285, z], COLORS.gold, 10);
    cylinder(header, 0.048, 0.035, [0, 0.49, z], 0xe8c46a, 10);
  }
  return header;
}

function makeModule(scene: THREE.Scene) {
  const module = addPart(scene, "module", [0, 0.17, -0.48], [0, 0.56, -0.08]);
  box(module, [1.92, 0.12, 1.17], [0, 0, 0], 0x26313b, 0.72);
  box(module, [1.82, 0.035, 0.78], [0, 0.078, 0.18], 0x9aa4aa, 0.32, 0.72);
  box(module, [1.62, 0.012, 0.58], [0, 0.102, 0.18], 0x7c8991, 0.42, 0.5);
  // Antenna region is a geometric illustration, not the exact RF artwork.
  box(module, [1.54, 0.012, 0.32], [0, 0.087, -0.37], 0x26313b, 0.6);
  for (let i = 0; i < 6; i++) {
    box(module, [1.35 - i * 0.07, 0.009, 0.014], [0, 0.097, -0.49 + i * 0.045], COLORS.gold, 0.42, 0.45);
  }
  box(module, [0.12, 0.018, 0.18], [0, 0.105, 0.18], 0x101820, 0.6);
  return module;
}

function makeUsb(scene: THREE.Scene) {
  const usb = addPart(scene, "usb", [0, 0.1, -2.42], [0, 0.42, -0.12]);
  box(usb, [0.78, 0.32, 0.44], [0, 0.1, 0], 0x9ca8b1, 0.28, 0.82);
  box(usb, [0.57, 0.13, 0.018], [0, 0.09, -0.226], 0x111a22, 0.45, 0.1);
  box(usb, [0.39, 0.035, 0.02], [0, 0.075, -0.237], 0xc39a56, 0.3, 0.64);
  for (let i = 0; i < 5; i++) {
    box(usb, [0.035, 0.014, 0.08], [-0.14 + i * 0.07, 0.055, -0.19], COLORS.gold, 0.3, 0.65);
  }
  return usb;
}

function makeBridge(scene: THREE.Scene) {
  const part = addPart(scene, "bridge", [-0.42, 0.12, -1.54], [-0.18, 0.36, 0]);
  box(part, [0.43, 0.16, 0.38], [0, 0.02, 0], 0x222b33, 0.35, 0.28);
  box(part, [0.31, 0.012, 0.27], [0, 0.108, 0], 0x353e46, 0.42, 0.25);
  for (let i = 0; i < 4; i++) {
    box(part, [0.055, 0.025, 0.035], [-0.16 + i * 0.105, -0.065, -0.18], COLORS.gold, 0.35, 0.5);
    box(part, [0.055, 0.025, 0.035], [-0.16 + i * 0.105, -0.065, 0.18], COLORS.gold, 0.35, 0.5);
  }
  return part;
}

function makeRegulator(scene: THREE.Scene) {
  const part = addPart(scene, "regulator", [0.47, 0.12, -1.54], [0.2, 0.34, 0]);
  box(part, [0.37, 0.19, 0.33], [0, 0.025, 0], 0x202a32, 0.42, 0.18);
  box(part, [0.28, 0.025, 0.23], [0, 0.125, 0], 0x4b555d, 0.42, 0.3);
  for (let i = 0; i < 3; i++) {
    box(part, [0.035, 0.025, 0.07], [-0.11 + i * 0.11, -0.085, 0], COLORS.gold, 0.35, 0.5);
  }
  return part;
}

function makeButton(scene: THREE.Scene, id: string, x: number, z: number) {
  const part = addPart(scene, id, [x, 0.11, z], [x * 1.25, 0.26, 0]);
  box(part, [0.28, 0.06, 0.28], [0, 0, 0], COLORS.silver, 0.35, 0.55);
  box(part, [0.17, 0.12, 0.17], [0, 0.085, 0], COLORS.black, 0.55);
  box(part, [0.13, 0.035, 0.13], [0, 0.16, 0], 0x333e47, 0.48);
  return part;
}

function makeLed(scene: THREE.Scene) {
  const part = addPart(scene, "led", [0.55, 0.1, -0.82], [0.34, 0.22, 0]);
  cylinder(part, 0.065, 0.1, [0, 0.05, 0], 0xc73635, 14);
  cylinder(part, 0.045, 0.035, [0, 0.115, 0], COLORS.red, 14);
  return part;
}

function makePassive(scene: THREE.Scene, id: string, x: number, z: number, color = 0x2a3034) {
  const part = addPart(scene, id, [x, 0.1, z], [x * 1.3, 0.2, 0]);
  box(part, [0.22, 0.075, 0.13], [0, 0.02, 0], color, 0.58, 0.08);
  box(part, [0.035, 0.082, 0.14], [-0.105, 0.02, 0], COLORS.silver, 0.28, 0.68);
  box(part, [0.035, 0.082, 0.14], [0.105, 0.02, 0], COLORS.silver, 0.28, 0.68);
  return part;
}

function addLighting(scene: THREE.Scene) {
  scene.add(new THREE.HemisphereLight(0xdcecff, 0x24352f, 2.1));
  const key = new THREE.DirectionalLight(0xffffff, 2.8);
  key.position.set(4, 7, 5);
  key.castShadow = true;
  key.shadow.mapSize.set(1024, 1024);
  scene.add(key);
  const fill = new THREE.DirectionalLight(0x8ab9ff, 0.8);
  fill.position.set(-5, 3, -4);
  scene.add(fill);
}

export default function Board3D({ exploded, resetKey, onSelect }: Props) {
  const hostRef = useRef<HTMLDivElement>(null);
  const [error, setError] = useState("");

  useEffect(() => {
    const host = hostRef.current;
    if (!host) return;

    let renderer: THREE.WebGLRenderer;
    try {
      renderer = new THREE.WebGLRenderer({ antialias: true, alpha: false });
    } catch {
      setError("تعذر تشغيل WebGL في هذا المتصفح. جرّب تحديث المتصفح أو فتح الصفحة في Chrome.");
      return;
    }
    setError("");
    renderer.setPixelRatio(Math.min(window.devicePixelRatio || 1, 1.6));
    renderer.setSize(host.clientWidth, host.clientHeight);
    renderer.shadowMap.enabled = true;
    renderer.shadowMap.type = THREE.PCFSoftShadowMap;
    renderer.outputColorSpace = THREE.SRGBColorSpace;
    renderer.toneMapping = THREE.ACESFilmicToneMapping;
    renderer.toneMappingExposure = 1.1;
    host.appendChild(renderer.domElement);

    const scene = new THREE.Scene();
    scene.background = new THREE.Color(0x0b1421);
    const camera = new THREE.PerspectiveCamera(36, host.clientWidth / host.clientHeight, 0.1, 100);
    camera.position.set(4.7, 5.7, 6.9);

    addLighting(scene);
    const floor = new THREE.Mesh(
      new THREE.CircleGeometry(7, 64),
      new THREE.MeshStandardMaterial({ color: 0x111e2c, roughness: 0.92 })
    );
    floor.rotation.x = -Math.PI / 2;
    floor.position.y = -0.19;
    floor.receiveShadow = true;
    scene.add(floor);

    makeBoard(scene);
    makeHeader(scene, "header-left", -1.17);
    makeHeader(scene, "header-right", 1.17);
    makeModule(scene);
    makeUsb(scene);
    makeBridge(scene);
    makeRegulator(scene);
    makeButton(scene, "boot", -0.62, -1.96);
    makeButton(scene, "enable", 0.62, -1.96);
    makeLed(scene);
    makePassive(scene, "capacitors", -0.84, -1.16, 0x2c333a);
    makePassive(scene, "resistors", 0.83, -1.12, 0x171d22);
    makePassive(scene, "power-circuit", 0.76, 0.34, 0x373b3c);

    const controls = new OrbitControls(camera, renderer.domElement);
    controls.enableDamping = true;
    controls.dampingFactor = 0.065;
    controls.minDistance = 4.2;
    controls.maxDistance = 13;
    controls.target.set(0, 0.05, 0);
    controls.maxPolarAngle = Math.PI * 0.49;

    const raycaster = new THREE.Raycaster();
    const pointer = new THREE.Vector2();
    const onPointerDown = (event: PointerEvent) => {
      const rect = renderer.domElement.getBoundingClientRect();
      pointer.x = ((event.clientX - rect.left) / rect.width) * 2 - 1;
      pointer.y = -((event.clientY - rect.top) / rect.height) * 2 + 1;
      raycaster.setFromCamera(pointer, camera);
      const hits = raycaster.intersectObjects(scene.children, true);
      for (const hit of hits) {
        let object: THREE.Object3D | null = hit.object;
        while (object && !object.userData.partId) object = object.parent;
        if (object?.userData.partId) {
          onSelect(String(object.userData.partId));
          return;
        }
      }
    };
    renderer.domElement.addEventListener("pointerdown", onPointerDown);

    const resize = () => {
      if (!host) return;
      camera.aspect = host.clientWidth / host.clientHeight;
      camera.updateProjectionMatrix();
      renderer.setSize(host.clientWidth, host.clientHeight);
    };
    const observer = new ResizeObserver(resize);
    observer.observe(host);

    let frame = 0;
    const animate = () => {
      frame = requestAnimationFrame(animate);
      controls.update();
      renderer.render(scene, camera);
    };
    animate();

    // Exposed locally to keep this scene self-contained and avoid rebuilding the model.
    (host as HTMLDivElement & { __scene?: THREE.Scene; __camera?: THREE.PerspectiveCamera; __controls?: OrbitControls }).__scene = scene;
    (host as HTMLDivElement & { __scene?: THREE.Scene; __camera?: THREE.PerspectiveCamera; __controls?: OrbitControls }).__camera = camera;
    (host as HTMLDivElement & { __scene?: THREE.Scene; __camera?: THREE.PerspectiveCamera; __controls?: OrbitControls }).__controls = controls;

    return () => {
      cancelAnimationFrame(frame);
      observer.disconnect();
      renderer.domElement.removeEventListener("pointerdown", onPointerDown);
      controls.dispose();
      scene.traverse((object) => {
        if (object instanceof THREE.Mesh) {
          object.geometry.dispose();
          const materials = Array.isArray(object.material) ? object.material : [object.material];
          materials.forEach((item) => item.dispose());
        }
      });
      renderer.dispose();
      if (renderer.domElement.parentElement === host) host.removeChild(renderer.domElement);
    };
  }, [onSelect]);

  useEffect(() => {
    const host = hostRef.current as (HTMLDivElement & {
      __scene?: THREE.Scene;
      __camera?: THREE.PerspectiveCamera;
      __controls?: OrbitControls;
    }) | null;
    if (!host?.__scene) return;
    host.__scene.children.forEach((object) => {
      const part = object as PartGroup;
      if (!part.partId || !part.home) return;
      const offset = part.userData.explodedOffset as THREE.Vector3;
      if (exploded) part.position.copy(part.home).add(offset);
      else part.position.copy(part.home);
    });
    if (host.__controls) {
      host.__controls.target.set(0, exploded ? 0.2 : 0.05, 0);
      host.__controls.update();
    }
  }, [exploded]);

  useEffect(() => {
    const host = hostRef.current as (HTMLDivElement & {
      __camera?: THREE.PerspectiveCamera;
      __controls?: OrbitControls;
    }) | null;
    if (!host?.__camera || !host.__controls) return;
    host.__camera.position.set(4.7, 5.7, 6.9);
    host.__controls.target.set(0, 0.05, 0);
    host.__controls.update();
  }, [resetKey]);

  return (
    <div className="scene-wrap">
      <div className="scene-canvas" ref={hostRef} />
      {error && <div className="scene-error">{error}</div>}
      <div className="scene-hint">اسحب للتدوير · قرّب بإصبعين · اضغط على قطعة لتحديدها</div>
      <div className="axis-mark"><span>3D</span><small>MODEL VIEW</small></div>
    </div>
  );
}