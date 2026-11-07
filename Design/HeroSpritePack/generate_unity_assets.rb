#!/usr/bin/env ruby
# frozen_string_literal: true

# Writes the deterministic Unity import metadata, clips, controllers and prefabs for the three
# generated sheets. GUIDs are constants: regenerating the pack never breaks serialized refs.

ROOT = File.expand_path('../..', __dir__)
ANIMATION = File.join(ROOT, 'Assets/Project/Animation')
ART = File.join(ROOT, 'Assets/Project/Art/Heroes')
MARKERS = File.join(ROOT, 'Assets/Project/Resources/HeroPerks')
PREFABS = File.join(ROOT, 'Assets/Project/Prefabs')

HEROES = {
  'Developer' => {
    texture: 'd37e1000000000000000000000000001',
    script: 'd37e2000000000000000000000000001',
    clip_base: 0,
    prefab: 'd37e5000000000000000000000000001',
    sprite_prefix: 'a',
    root_sprite: 'c0000000000000000000000000000000'
  },
  'Politician' => {
    texture: 'd37e1000000000000000000000000002',
    script: 'd37e2000000000000000000000000002',
    clip_base: 10,
    prefab: 'd37e5000000000000000000000000002',
    sprite_prefix: 'b',
    root_sprite: 'd0000000000000000000000000000000'
  },
  'Druid' => {
    texture: 'd37e1000000000000000000000000003',
    # The existing eight-direction component is character-agnostic; reusing it avoids game-code edits.
    script: 'd37e2000000000000000000000000001',
    clip_base: 20,
    # Preserve the original Druid prefab GUID referenced by Game.unity.
    prefab: 'dde182f8acf93ec4fb17cd1848ec712e',
    # Game.unity also serializes the prefab root's local file ID, not only its GUID.
    prefab_root: 3_096_277_343_389_369_540,
    sprite_prefix: 'c',
    root_sprite: 'e0000000000000000000000000000000'
  }
}.freeze
DIRECTIONS = %w[Idle Up UpRight Down DownRight Side].freeze
# Existing cardinal assets keep their original GUID suffixes; the diagonal clips append 5 and 6.
GUID_SUFFIX = { 'Idle' => 1, 'Up' => 2, 'Down' => 3, 'Side' => 4,
                'UpRight' => 5, 'DownRight' => 6 }.freeze

def write(path, contents)
  FileUtils.mkdir_p(File.dirname(path))
  File.write(path, contents)
end

require 'fileutils'

def native_meta(guid, object_id)
  <<~META
    fileFormatVersion: 2
    guid: #{guid}
    NativeFormatImporter:
      externalObjects: {}
      mainObjectFileID: #{object_id}
      userData:
      assetBundleName:
      assetBundleVariant:
  META
end

def texture_meta(hero, guid)
  entries = DIRECTIONS.each_with_index.flat_map do |direction, row|
    4.times.map do |frame|
      id = 100_000_001 + row * 4 + frame
      name = "#{hero}_#{direction}_#{frame}"
      "  - first: {213: #{id}}\n    second: #{name}"
    end
  end.join("\n")

  sprites = DIRECTIONS.each_with_index.flat_map do |direction, row|
    4.times.map do |frame|
      id = 100_000_001 + row * 4 + frame
      name = "#{hero}_#{direction}_#{frame}"
      y = (DIRECTIONS.length - 1 - row) * 96
      sprite_id = HEROES.fetch(hero)[:sprite_prefix] + format('%031x', row * 4 + frame + 1)
      <<~SPRITE.chomp
        - serializedVersion: 2
          name: #{name}
          rect: {serializedVersion: 2, x: #{frame * 96}, y: #{y}, width: 96, height: 96}
          alignment: 0
          pivot: {x: 0.5, y: 0.5}
          border: {x: 0, y: 0, z: 0, w: 0}
          outline: []
          physicsShape: []
          tessellationDetail: 0
          bones: []
          spriteID: #{sprite_id}
          internalID: #{id}
          vertices: []
          indices:
          edges: []
          weights: []
      SPRITE
    end
  end.join("\n")

  names = DIRECTIONS.each_with_index.flat_map do |direction, row|
    4.times.map { |frame| "      #{hero}_#{direction}_#{frame}: #{100_000_001 + row * 4 + frame}" }
  end.join("\n")

  <<~META
    fileFormatVersion: 2
    guid: #{guid}
    TextureImporter:
      internalIDToNameTable:
    #{entries}
      externalObjects: {}
      serializedVersion: 12
      mipmaps:
        mipMapMode: 0
        enableMipMap: 0
        sRGBTexture: 1
        linearTexture: 0
        fadeOut: 0
        borderMipMap: 0
        mipMapsPreserveCoverage: 0
        alphaTestReferenceValue: 0.5
        mipMapFadeDistanceStart: 1
        mipMapFadeDistanceEnd: 3
      bumpmap:
        convertToNormalMap: 0
        externalNormalMap: 0
        heightScale: 0.25
        normalMapFilter: 0
      isReadable: 0
      streamingMipmaps: 0
      streamingMipmapsPriority: 0
      vTOnly: 0
      ignoreMasterTextureLimit: 0
      grayScaleToAlpha: 0
      generateCubemap: 6
      cubemapConvolution: 0
      seamlessCubemap: 0
      textureFormat: 1
      maxTextureSize: 2048
      textureSettings:
        serializedVersion: 2
        filterMode: 0
        aniso: 1
        mipBias: 0
        wrapU: 1
        wrapV: 1
        wrapW: 1
      nPOTScale: 0
      lightmap: 0
      compressionQuality: 50
      spriteMode: 2
      spriteExtrude: 1
      spriteMeshType: 1
      alignment: 0
      spritePivot: {x: 0.5, y: 0.5}
      spritePixelsToUnits: 32
      spriteBorder: {x: 0, y: 0, z: 0, w: 0}
      spriteGenerateFallbackPhysicsShape: 0
      alphaUsage: 1
      alphaIsTransparency: 1
      spriteTessellationDetail: -1
      textureType: 8
      textureShape: 1
      singleChannelComponent: 0
      platformSettings:
      - serializedVersion: 3
        buildTarget: DefaultTexturePlatform
        maxTextureSize: 2048
        resizeAlgorithm: 0
        textureFormat: -1
        textureCompression: 0
        compressionQuality: 50
        crunchedCompression: 0
        allowsAlphaSplitting: 0
        overridden: 0
        androidETC2FallbackOverride: 0
        forceMaximumCompressionQuality_BC6H_BC7: 0
      spriteSheet:
        serializedVersion: 2
        sprites:
    #{sprites.lines.map { |line| "    #{line}" }.join}    outline: []
        physicsShape: []
        bones: []
        spriteID: #{HEROES.fetch(hero)[:root_sprite]}
        internalID: 0
        vertices: []
        indices:
        edges: []
        weights: []
        secondaryTextures: []
        nameFileIdTable:
    #{names}
      userData:
      assetBundleName:
      assetBundleVariant:
  META
end

def clip_yaml(hero, direction, texture_guid, first_id)
  frames = 4.times.map do |frame|
    time = frame.zero? ? '0' : format('%.3f', frame * 0.125)
    "    - time: #{time}\n      value: {fileID: #{first_id + frame}, guid: #{texture_guid}, type: 3}"
  end.join("\n")
  mappings = 4.times.map { |frame| "    - {fileID: #{first_id + frame}, guid: #{texture_guid}, type: 3}" }.join("\n")
  <<~YAML
    %YAML 1.1
    %TAG !u! tag:unity3d.com,2011:
    --- !u!74 &7400000
    AnimationClip:
      m_ObjectHideFlags: 0
      m_CorrespondingSourceObject: {fileID: 0}
      m_PrefabInstance: {fileID: 0}
      m_PrefabAsset: {fileID: 0}
      m_Name: #{hero}_#{direction}
      serializedVersion: 7
      m_Legacy: 0
      m_Compressed: 0
      m_UseHighQualityCurve: 1
      m_RotationCurves: []
      m_CompressedRotationCurves: []
      m_EulerCurves: []
      m_PositionCurves: []
      m_ScaleCurves: []
      m_FloatCurves: []
      m_PPtrCurves:
      - serializedVersion: 2
        curve:
    #{frames}
        attribute: m_Sprite
        path:
        classID: 212
        script: {fileID: 0}
        flags: 2
      m_SampleRate: 8
      m_WrapMode: 0
      m_Bounds:
        m_Center: {x: 0, y: 0, z: 0}
        m_Extent: {x: 0, y: 0, z: 0}
      m_ClipBindingConstant:
        genericBindings:
        - serializedVersion: 2
          path: 0
          attribute: 0
          script: {fileID: 0}
          typeID: 212
          customType: 23
          isPPtrCurve: 1
          isIntCurve: 0
          isSerializeReferenceCurve: 0
        pptrCurveMapping:
    #{mappings}
      m_AnimationClipSettings:
        serializedVersion: 2
        m_AdditiveReferencePoseClip: {fileID: 0}
        m_AdditiveReferencePoseTime: 0
        m_StartTime: 0
        m_StopTime: 0.5
        m_OrientationOffsetY: 0
        m_Level: 0
        m_CycleOffset: 0
        m_HasAdditiveReferencePose: 0
        m_LoopTime: 1
        m_LoopBlend: 0
        m_LoopBlendOrientation: 0
        m_LoopBlendPositionY: 0
        m_LoopBlendPositionXZ: 0
        m_KeepOriginalOrientation: 0
        m_KeepOriginalPositionY: 1
        m_KeepOriginalPositionXZ: 0
        m_HeightFromFeet: 0
        m_Mirror: 0
      m_EditorCurves: []
      m_EulerEditorCurves: []
      m_HasGenericRootTransform: 0
      m_HasMotionFloatCurves: 0
      m_Events: []
  YAML
end

def controller_yaml(hero, direction, clip_guid)
  <<~YAML
    %YAML 1.1
    %TAG !u! tag:unity3d.com,2011:
    --- !u!91 &9100000
    AnimatorController:
      m_ObjectHideFlags: 0
      m_CorrespondingSourceObject: {fileID: 0}
      m_PrefabInstance: {fileID: 0}
      m_PrefabAsset: {fileID: 0}
      m_Name: #{hero}_#{direction}_Controller
      serializedVersion: 5
      m_AnimatorParameters: []
      m_AnimatorLayers:
      - serializedVersion: 5
        m_Name: Base Layer
        m_StateMachine: {fileID: 1107000}
        m_Mask: {fileID: 0}
        m_Motions: []
        m_Behaviours: []
        m_BlendingMode: 0
        m_SyncedLayerIndex: -1
        m_DefaultWeight: 0
        m_IKPass: 0
        m_SyncedLayerAffectsTiming: 0
        m_Controller: {fileID: 9100000}
    --- !u!1107 &1107000
    AnimatorStateMachine:
      serializedVersion: 6
      m_ObjectHideFlags: 1
      m_CorrespondingSourceObject: {fileID: 0}
      m_PrefabInstance: {fileID: 0}
      m_PrefabAsset: {fileID: 0}
      m_Name: Base Layer
      m_ChildStates:
      - serializedVersion: 1
        m_State: {fileID: 1102000}
        m_Position: {x: 200, y: 0, z: 0}
      m_ChildStateMachines: []
      m_AnyStateTransitions: []
      m_EntryTransitions: []
      m_StateMachineTransitions: {}
      m_StateMachineBehaviours: []
      m_AnyStatePosition: {x: 50, y: 20, z: 0}
      m_EntryPosition: {x: 50, y: 120, z: 0}
      m_ExitPosition: {x: 800, y: 120, z: 0}
      m_ParentStateMachinePosition: {x: 800, y: 20, z: 0}
      m_DefaultState: {fileID: 1102000}
    --- !u!1102 &1102000
    AnimatorState:
      serializedVersion: 6
      m_ObjectHideFlags: 1
      m_CorrespondingSourceObject: {fileID: 0}
      m_PrefabInstance: {fileID: 0}
      m_PrefabAsset: {fileID: 0}
      m_Name: #{hero}_#{direction}
      m_Speed: 1
      m_CycleOffset: 0
      m_Transitions: []
      m_StateMachineBehaviours: []
      m_Position: {x: 50, y: 50, z: 0}
      m_IKOnFeet: 0
      m_WriteDefaultValues: 1
      m_Mirror: 0
      m_SpeedParameterActive: 0
      m_MirrorParameterActive: 0
      m_CycleOffsetParameterActive: 0
      m_TimeParameterActive: 0
      m_Motion: {fileID: 7400000, guid: #{clip_guid}, type: 2}
      m_Tag:
      m_SpeedParameter:
      m_MirrorParameter:
      m_CycleOffsetParameter:
      m_TimeParameter:
  YAML
end

def prefab_yaml(hero, data, controllers)
  root_id = data.fetch(:prefab_root, 100_000)
  <<~YAML
    %YAML 1.1
    %TAG !u! tag:unity3d.com,2011:
    --- !u!1 &#{root_id}
    GameObject:
      m_ObjectHideFlags: 0
      m_CorrespondingSourceObject: {fileID: 0}
      m_PrefabInstance: {fileID: 0}
      m_PrefabAsset: {fileID: 0}
      serializedVersion: 6
      m_Component:
      - component: {fileID: 400000}
      - component: {fileID: 21200000}
      - component: {fileID: 9500000}
      - component: {fileID: 11400000}
      m_Layer: 0
      m_Name: Appearance #{hero}
      m_TagString: Player
      m_Icon: {fileID: 0}
      m_NavMeshLayer: 0
      m_StaticEditorFlags: 0
      m_IsActive: 1
    --- !u!4 &400000
    Transform:
      m_ObjectHideFlags: 0
      m_CorrespondingSourceObject: {fileID: 0}
      m_PrefabInstance: {fileID: 0}
      m_PrefabAsset: {fileID: 0}
      m_GameObject: {fileID: #{root_id}}
      serializedVersion: 2
      m_LocalRotation: {x: 0, y: 0, z: 0, w: 1}
      m_LocalPosition: {x: 0, y: 0, z: 0}
      m_LocalScale: {x: 1, y: 1, z: 1}
      m_ConstrainProportionsScale: 0
      m_Children: []
      m_Father: {fileID: 0}
      m_LocalEulerAnglesHint: {x: 0, y: 0, z: 0}
    --- !u!212 &21200000
    SpriteRenderer:
      m_ObjectHideFlags: 0
      m_CorrespondingSourceObject: {fileID: 0}
      m_PrefabInstance: {fileID: 0}
      m_PrefabAsset: {fileID: 0}
      m_GameObject: {fileID: #{root_id}}
      m_Enabled: 1
      m_CastShadows: 0
      m_ReceiveShadows: 0
      m_DynamicOccludee: 1
      m_StaticShadowCaster: 0
      m_MotionVectors: 1
      m_LightProbeUsage: 1
      m_ReflectionProbeUsage: 1
      m_RayTracingMode: 0
      m_RayTraceProcedural: 0
      m_RenderingLayerMask: 1
      m_RendererPriority: 0
      m_Materials:
      - {fileID: 10754, guid: 0000000000000000f000000000000000, type: 0}
      m_SortingLayerID: -1477539809
      m_SortingLayer: -2
      m_SortingOrder: 1
      m_Sprite: {fileID: 100000001, guid: #{data[:texture]}, type: 3}
      m_Color: {r: 1, g: 1, b: 1, a: 1}
      m_FlipX: 0
      m_FlipY: 0
      m_DrawMode: 0
      m_Size: {x: 3, y: 3}
      m_AdaptiveModeThreshold: 0.5
      m_SpriteTileMode: 0
      m_WasSpriteAssigned: 1
      m_MaskInteraction: 0
      m_SpriteSortPoint: 0
    --- !u!95 &9500000
    Animator:
      serializedVersion: 5
      m_ObjectHideFlags: 0
      m_CorrespondingSourceObject: {fileID: 0}
      m_PrefabInstance: {fileID: 0}
      m_PrefabAsset: {fileID: 0}
      m_GameObject: {fileID: #{root_id}}
      m_Enabled: 1
      m_Avatar: {fileID: 0}
      m_Controller: {fileID: 9100000, guid: #{controllers['Idle']}, type: 2}
      m_CullingMode: 0
      m_UpdateMode: 0
      m_ApplyRootMotion: 0
      m_LinearVelocityBlending: 0
      m_StabilizeFeet: 0
      m_WarningMessage:
      m_HasTransformHierarchy: 1
      m_AllowConstantClipSamplingOptimization: 1
      m_KeepAnimatorStateOnDisable: 0
      m_WriteDefaultValuesOnDisable: 0
    --- !u!114 &11400000
    MonoBehaviour:
      m_ObjectHideFlags: 0
      m_CorrespondingSourceObject: {fileID: 0}
      m_PrefabInstance: {fileID: 0}
      m_PrefabAsset: {fileID: 0}
      m_GameObject: {fileID: #{root_id}}
      m_Enabled: 1
      m_EditorHideFlags: 0
      m_Script: {fileID: 11500000, guid: #{data[:script]}, type: 3}
      m_Name:
      m_EditorClassIdentifier:
      idleController: {fileID: 9100000, guid: #{controllers['Idle']}, type: 2}
      upController: {fileID: 9100000, guid: #{controllers['Up']}, type: 2}
      upRightController: {fileID: 9100000, guid: #{controllers['UpRight']}, type: 2}
      downController: {fileID: 9100000, guid: #{controllers['Down']}, type: 2}
      downRightController: {fileID: 9100000, guid: #{controllers['DownRight']}, type: 2}
      sideController: {fileID: 9100000, guid: #{controllers['Side']}, type: 2}
  YAML
end

def marker_meta(guid)
  <<~META
    fileFormatVersion: 2
    guid: #{guid}
    TextureImporter:
      internalIDToNameTable: []
      externalObjects: {}
      serializedVersion: 12
      mipmaps:
        mipMapMode: 0
        enableMipMap: 0
        sRGBTexture: 1
        linearTexture: 0
        fadeOut: 0
        borderMipMap: 0
        mipMapsPreserveCoverage: 0
        alphaTestReferenceValue: 0.5
        mipMapFadeDistanceStart: 1
        mipMapFadeDistanceEnd: 3
      textureSettings:
        serializedVersion: 2
        filterMode: 0
        aniso: 1
        mipBias: 0
        wrapU: 1
        wrapV: 1
        wrapW: 1
      nPOTScale: 0
      spriteMode: 1
      spritePixelsToUnits: 32
      spriteGenerateFallbackPhysicsShape: 0
      alphaUsage: 1
      alphaIsTransparency: 1
      textureType: 8
      textureShape: 1
      singleChannelComponent: 0
      spriteSheet:
        serializedVersion: 2
        sprites: []
        outline: []
        physicsShape: []
        bones: []
        spriteID: 5e97eb03825dee720800000000000000
        internalID: 0
        vertices: []
        indices:
        edges: []
        weights: []
        secondaryTextures: []
        nameFileIdTable: {}
      userData:
      assetBundleName:
      assetBundleVariant:
  META
end

HEROES.each do |hero, data|
  write(File.join(ART, "#{hero}.png.meta"), texture_meta(hero, data[:texture]))
  controllers = {}
  DIRECTIONS.each_with_index do |direction, index|
    suffix = data[:clip_base] + GUID_SUFFIX.fetch(direction)
    clip_guid = "d37e3#{format('%027d', suffix)}"
    controller_guid = "d37e4#{format('%027d', suffix)}"
    stem = "#{hero}_#{direction}"
    write(File.join(ANIMATION, "#{stem}.anim"), clip_yaml(hero, direction, data[:texture], 100_000_001 + index * 4))
    write(File.join(ANIMATION, "#{stem}.anim.meta"), native_meta(clip_guid, 7_400_000))
    write(File.join(ANIMATION, "#{stem}_Controller.controller"), controller_yaml(hero, direction, clip_guid))
    write(File.join(ANIMATION, "#{stem}_Controller.controller.meta"), native_meta(controller_guid, 9_100_000))
    controllers[direction] = controller_guid
  end
  prefab = File.join(PREFABS, "Appearance #{hero}.prefab")
  write(prefab, prefab_yaml(hero, data, controllers))
  write("#{prefab}.meta", <<~META)
    fileFormatVersion: 2
    guid: #{data[:prefab]}
    PrefabImporter:
      externalObjects: {}
      userData:
      assetBundleName:
      assetBundleVariant:
  META
end

write(File.join(MARKERS, 'DeveloperDuck.png.meta'), marker_meta('d37e6000000000000000000000000001'))
write(File.join(MARKERS, 'PoliticianRosette.png.meta'), marker_meta('d37e6000000000000000000000000002'))

write("#{ART}.meta", <<~META) unless File.exist?("#{ART}.meta")
  fileFormatVersion: 2
  guid: d37e7000000000000000000000000001
  folderAsset: yes
  DefaultImporter:
    externalObjects: {}
    userData:
    assetBundleName:
    assetBundleVariant:
META
write("#{MARKERS}.meta", <<~META) unless File.exist?("#{MARKERS}.meta")
  fileFormatVersion: 2
  guid: d37e7000000000000000000000000002
  folderAsset: yes
  DefaultImporter:
    externalObjects: {}
    userData:
    assetBundleName:
    assetBundleVariant:
META
