using Gaia.Internal;
using PWCommon3;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
namespace Gaia
{
    [CustomEditor(typeof(TerrainLoader))]
    public class TerrainLoaderEditor : PWEditor, IPWEditor
    {
        private TerrainLoader m_gaiaTerrainLoader;
        private EditorUtils m_editorUtils;

        public void OnSceneGUI()
        {
            //Do not perform any loading / unloading actions while the mouse key is down
            if (Event.current.isMouse)
            {
                if (Event.current.button == 0 && Event.current.type == EventType.MouseDrag)
                {
                    m_gaiaTerrainLoader.m_beingDragged = true;
                }
                else
                {
                    m_gaiaTerrainLoader.m_beingDragged = false;
                }
            }
            
        }


        public void OnEnable()
        {
            m_gaiaTerrainLoader = (TerrainLoader)target;
            m_gaiaTerrainLoader.m_isSelected = true;
            //Init editor utils
            if (m_editorUtils == null)
            {
                // Get editor utils for this
                m_editorUtils = PWApp.GetEditorUtils(this);
            }
        }

        public void OnDisable()
        {
            if (m_gaiaTerrainLoader != null)
            {
                m_gaiaTerrainLoader.m_isSelected = false;
                m_gaiaTerrainLoader.UpdateTerrains();
            }
        }

        public override void OnInspectorGUI()
        {
            m_editorUtils.Initialize();
            m_editorUtils.Panel("TerrainLoader", TerrainLoader, false, true, true);
            //DrawDefaultInspector();


        }

        private void TerrainLoader(bool helpEnabled)
        {
            bool currentGUIState = GUI.enabled;
            if (!TerrainLoaderManager.Instance.TerrainSceneStorage.m_terrainLoadingEnabled)
            {
                EditorGUILayout.HelpBox(m_editorUtils.GetTextValue("AutoLoadTerrainsDisabled"), MessageType.Warning);
                GUI.enabled = false;
            }


            m_gaiaTerrainLoader.LoadMode = (LoadMode)m_editorUtils.EnumPopup("LoadMode", m_gaiaTerrainLoader.LoadMode, helpEnabled);
            if (m_gaiaTerrainLoader.LoadMode == LoadMode.RuntimeAlways)
            {
                EditorGUI.indentLevel++;
                m_editorUtils.InlineHelp("RefreshRates", helpEnabled);
                m_gaiaTerrainLoader.m_minRefreshDistance = m_editorUtils.FloatField("MinRefreshDistance", m_gaiaTerrainLoader.m_minRefreshDistance, helpEnabled);
                m_gaiaTerrainLoader.m_maxRefreshDistance = m_editorUtils.FloatField("MaxRefreshDistance", m_gaiaTerrainLoader.m_maxRefreshDistance, helpEnabled);
                m_gaiaTerrainLoader.m_minRefreshMS = m_editorUtils.FloatField("MinRefreshMS", m_gaiaTerrainLoader.m_minRefreshMS, helpEnabled);
                m_gaiaTerrainLoader.m_maxRefreshMS = m_editorUtils.FloatField("MaxRefreshMS", m_gaiaTerrainLoader.m_maxRefreshMS, helpEnabled);
                EditorGUI.indentLevel--;
            }
            m_editorUtils.Heading("LoadRange");
            EditorGUI.indentLevel++;
            m_gaiaTerrainLoader.m_followTransform = m_editorUtils.Toggle("FollowTransform", m_gaiaTerrainLoader.m_followTransform, helpEnabled);
            if (!m_gaiaTerrainLoader.m_followTransform)
            {
                m_gaiaTerrainLoader.m_loadingBounds.center = m_editorUtils.Vector3Field("LoadingBoundsCenter", m_gaiaTerrainLoader.m_loadingBounds.center, helpEnabled);
            }
            m_gaiaTerrainLoader.m_loadingBounds.extents = m_editorUtils.Vector3Field("LoadingBoundsExtents", m_gaiaTerrainLoader.m_loadingBounds.extents, helpEnabled);
            EditorGUI.indentLevel--;

            m_gaiaTerrainLoader.UpdateTerrains();
            GUI.enabled = currentGUIState;
        }
    }
}